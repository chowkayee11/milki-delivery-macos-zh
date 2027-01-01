using Mono.Cecil;
using Mono.Cecil.Cil;

var (macDirectory, windowsDirectory, output) = (args[0], args[1], args[2]);
Directory.CreateDirectory(output);
using var plugin = ModuleDefinition.ReadModule(Path.Combine(windowsDirectory, "MilkiChinese.dll"));
var type = plugin.Types.Single(t => t.Name == "MilkiChinese");
var prepare = type.Methods.Single(m => m.Name == "Prepare");
var translate = type.Methods.Single(m => m.Name == "Translate");
var load = type.Methods.Single(m => m.Name == "Load");

var pathLookup = new MethodDefinition("GetPluginDirectory",
    MethodAttributes.Static | MethodAttributes.Private, plugin.TypeSystem.String);
type.Methods.Add(pathLookup);
var getType = (MethodReference)prepare.Body.Instructions.First(i =>
    i.Operand is MethodReference m && m.Name == "GetTypeFromHandle").Operand;
var core = plugin.TypeSystem.CoreLibrary;
var assembly = new TypeReference("System.Reflection", "Assembly", plugin, core);
var getAssembly = new MethodReference("get_Assembly", assembly, getType.ReturnType) { HasThis = true };
var getLocation = new MethodReference("get_Location", plugin.TypeSystem.String, assembly) { HasThis = true };
var getDirectory = new MethodReference("GetDirectoryName", plugin.TypeSystem.String,
    new TypeReference("System.IO", "Path", plugin, core));
getDirectory.Parameters.Add(new ParameterDefinition(plugin.TypeSystem.String));
var pathIL = pathLookup.Body.GetILProcessor();
pathIL.Emit(OpCodes.Ldtoken, type);
pathIL.Emit(OpCodes.Call, getType);
pathIL.Emit(OpCodes.Callvirt, getAssembly);
pathIL.Emit(OpCodes.Callvirt, getLocation);
pathIL.Emit(OpCodes.Call, getDirectory);
pathIL.Emit(OpCodes.Ret);
foreach (var method in new[] { load, prepare })
{
    var dataPath = method.Body.Instructions.Single(i =>
        i.Operand is MethodReference m && m.DeclaringType.FullName == "UnityEngine.Application" && m.Name == "get_dataPath");
    dataPath.Operand = pathLookup;
}
prepare.Body.Instructions.Single(i => i.Operand as string ==
    "../MilkiChinese/fonts/NotoSansCJKsc-Regular.otf").Operand = "../MilkiChinese/fonts/XiaolaiSC-Regular.ttf";
prepare.Body.Instructions.Single(i => i.Operand as string ==
    "[MilkiChinese] Open font Noto Sans CJK SC ready").Operand = "[MilkiChinese] Xiaolai SC ready";

// The Windows plugin adds a promotional overlay after translating the component.
var promoStart = prepare.Body.Instructions.Single(i => i.Operand as string == "Play").Previous;
var handler = prepare.Body.ExceptionHandlers.Single();
foreach (var instruction in prepare.Body.Instructions.SkipWhile(i => i != promoStart.Next)
             .TakeWhile(i => i != handler.HandlerStart).ToArray())
    prepare.Body.Instructions.Remove(instruction);
promoStart.OpCode = OpCodes.Leave;
promoStart.Operand = handler.HandlerEnd;
foreach (var method in type.Methods.Where(m => m.Name.Contains("AddPromo")).ToArray())
    type.Methods.Remove(method);
plugin.Types.Remove(plugin.Types.Single(t => t.Name == "MilkiPromoVisibility"));
plugin.Write(Path.Combine(output, plugin.Name));

foreach (var file in new[] { "Assembly-CSharp.dll", "Unity.TextMeshPro.dll" })
{
    using var mac = ModuleDefinition.ReadModule(Path.Combine(macDirectory, file));
    using var windows = ModuleDefinition.ReadModule(Path.Combine(windowsDirectory, file));
    var macMethods = mac.GetTypes().SelectMany(t => t.Methods).ToDictionary(m => m.FullName);
    int count = 0;
    foreach (var reference in windows.GetTypes().SelectMany(t => t.Methods).Where(m => m.HasBody))
    {
        var hooks = reference.Body.Instructions.Where(i =>
            i.Operand is MethodReference m && m.DeclaringType.FullName == type.FullName).ToArray();
        if (hooks.Length == 0) continue;
        var hook = (MethodReference)hooks.Single().Operand;
        var target = macMethods[reference.FullName];
        var il = target.Body.GetILProcessor();
        var imported = mac.ImportReference(hook.Name switch
        {
            "Translate" => translate,
            "Prepare" => prepare,
            _ => throw new InvalidOperationException(hook.FullName)
        });
        if (file == "Assembly-CSharp.dll")
        {
            if (reference.DeclaringType.Name != "DialogueBubble" || reference.Name != "StartLine")
                throw new InvalidOperationException(reference.FullName);
            var store = target.Body.Instructions.Single(i => i.OpCode == OpCodes.Stfld &&
                i.Operand is FieldReference f && f.Name == "_currentLine");
            if (store.Previous.Operand is not FieldReference dialogue || dialogue.Name != "Dialogue")
                throw new InvalidOperationException("Unexpected dialogue assignment.");
            il.InsertBefore(store, il.Create(OpCodes.Call, imported));
        }
        else
        {
            var first = target.Body.Instructions[0];
            if (hook.Name == "Translate" && reference.DeclaringType.Name == "TMP_Text" &&
                target.Parameters[0].ParameterType.FullName == "System.String")
            {
                il.InsertBefore(first, il.Create(OpCodes.Ldarg_1));
                il.InsertBefore(first, il.Create(OpCodes.Call, imported));
                il.InsertBefore(first, il.Create(OpCodes.Starg_S, target.Parameters[0]));
            }
            else if (hook.Name == "Prepare" && target.Name == "OnEnable")
            {
                il.InsertBefore(first, il.Create(OpCodes.Ldarg_0));
                il.InsertBefore(first, il.Create(OpCodes.Call, imported));
            }
            else throw new InvalidOperationException(reference.FullName);
        }
        Console.WriteLine($"{hook.Name} {target.FullName}");
        count++;
    }
    if (count != (file == "Assembly-CSharp.dll" ? 1 : 13))
        throw new InvalidOperationException($"Unexpected hook count {count}: {file}");
    if (file == "Assembly-CSharp.dll")
    {
        using var helper = ModuleDefinition.ReadModule(args[3]);
        var questType = helper.GetType("MilkiQuestText");
        var bodies = questType.Methods.ToDictionary(method => method.Name, method => method.Body);
        helper.Types.Remove(questType);
        mac.Types.Add(questType);
        foreach (var resolve in questType.Methods)
        {
        var body = bodies[resolve.Name];
        resolve.ReturnType = mac.TypeSystem.String;
        resolve.Parameters[0].ParameterType = mac.TypeSystem.String;
        foreach (var local in body.Variables)
            local.VariableType = mac.ImportReference(local.VariableType);
        foreach (var instruction in body.Instructions)
            if (instruction.Operand is MethodReference called)
                instruction.Operand = mac.ImportReference(called.DeclaringType.Name == "MilkiChinese" ? translate : called);

        }
        foreach (var (className, methodName, inputName) in new[]
        {
            ("QuestObjectiveDisplay", "Refresh", "Text"),
            ("QuestsBookPanel", "RefreshSelected", "GetHint"),
            ("InteractionChoiceButton", "Refresh", "ContentText")
        })
        {
            var method = mac.GetType(className).Methods.Single(m => m.Name == methodName);
            var setter = method.Body.Instructions.Single(i =>
                i.Operand is MethodReference call && call.Name == "set_text" &&
                (i.Previous.Operand is MethodReference producer && producer.Name == inputName ||
                 i.Previous.Operand is FieldReference field && field.Name == inputName));
            var il = method.Body.GetILProcessor();
            il.InsertBefore(setter, il.Create(OpCodes.Call, questType.Methods.Single(m =>
                m.Name == (className == "InteractionChoiceButton" ? "ResolveChoice" : "Resolve"))));
        }
    }
    mac.Write(Path.Combine(output, file));
}
