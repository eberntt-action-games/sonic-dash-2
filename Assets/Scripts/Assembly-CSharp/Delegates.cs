using System;
using System.Reflection;
using System.Reflection.Emit;

public class Delegates
{
	private static event Action Acts;

	private static void Test()
	{
		Action acts = Delegates.Acts;
		Delegates.Acts = null;
		acts.Execute();
	}

	public static Delegate Make(EventInfo _eventInfo, Action _action)
	{
		Type eventHandlerType = _eventInfo.EventHandlerType;
		Acts += _action;
		DynamicMethod dynamicMethod = new DynamicMethod(string.Empty, MethodAttributes.Static | MethodAttributes.Final, CallingConventions.Standard, GetDelegateReturnType(eventHandlerType), GetDelegateParameterTypes(eventHandlerType), typeof(Delegates), false);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		iLGenerator.EmitCall(OpCodes.Call, new Action(Test).Method, null);
		iLGenerator.Emit(OpCodes.Ret);
		return dynamicMethod.CreateDelegate(eventHandlerType);
	}

	private static Type[] GetDelegateParameterTypes(Type d)
	{
		if (d.BaseType != typeof(MulticastDelegate))
		{
			throw new ApplicationException("Not a delegate.");
		}
		MethodInfo method = d.GetMethod("Invoke");
		if (method == null)
		{
			throw new ApplicationException("Not a delegate.");
		}
		ParameterInfo[] parameters = method.GetParameters();
		Type[] array = new Type[parameters.Length];
		for (int i = 0; i < parameters.Length; i++)
		{
			array[i] = parameters[i].ParameterType;
		}
		return array;
	}

	private static Type GetDelegateReturnType(Type d)
	{
		if (d.BaseType != typeof(MulticastDelegate))
		{
			throw new ApplicationException("Not a delegate.");
		}
		MethodInfo method = d.GetMethod("Invoke");
		if (method == null)
		{
			throw new ApplicationException("Not a delegate.");
		}
		return method.ReturnType;
	}
}
