using System;
using UnityEngine;

[Serializable]
public class TypeSerialized : ISerializationCallbackReceiver
{
	private Type type;

	[SerializeField]
	private string typeName;

	public Type Type
	{
		get
		{
			return type;
		}
	}

	private TypeSerialized(Type _type)
	{
		type = _type;
	}

	public static implicit operator Type(TypeSerialized d)
	{
		return GetType(d);
	}

	public static implicit operator TypeSerialized(Type d)
	{
		return new TypeSerialized(d);
	}

	public override bool Equals(object obj)
	{
		if (type == null && obj == null)
		{
			return true;
		}
		TypeSerialized typeSerialized = obj as TypeSerialized;
		if (typeSerialized != null)
		{
			return this == typeSerialized;
		}
		return false;
	}

	public override int GetHashCode()
	{
		Type type = GetType(this);
		return (type == null) ? (-1) : type.GetHashCode();
	}

	public static Type GetType(TypeSerialized _type)
	{
		return ((object)_type == null) ? null : _type.type;
	}

	public static bool operator ==(TypeSerialized f1, TypeSerialized f2)
	{
		if (object.ReferenceEquals(f1, f2))
		{
			return true;
		}
		return GetType(f1) == GetType(f2);
	}

	public static bool operator !=(TypeSerialized f1, TypeSerialized f2)
	{
		return !(f1 == f2);
	}

	public override string ToString()
	{
		return (Type == null) ? string.Empty : Type.Name;
	}

	public virtual void OnAfterDeserialize()
	{
		type = ((typeName == null) ? null : Type.GetType(typeName));
	}

	public virtual void OnBeforeSerialize()
	{
		if (typeName == null && type != null)
		{
			typeName = type.AssemblyQualifiedName;
		}
	}
}
