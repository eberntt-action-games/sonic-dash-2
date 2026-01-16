using System;
using JetBrains.Annotations;

namespace Foranj.SDK
{
	public class WeakReference<T> : WeakReference where T : class
	{
		public WeakReference(T _value)
			: base(_value)
		{
		}

		[CanBeNull]
		public T Get()
		{
			return Target as T;
		}

		public bool Exists()
		{
			return Get() != null;
		}

		[CanBeNull]
		public static T Get(WeakReference<T> _ref)
		{
			if ((object)_ref == null)
			{
				return (T)null;
			}
			return _ref.Get();
		}

		public static bool Exists(WeakReference<T> _ref)
		{
			return Get(_ref) != null;
		}

		public void Set(T _value)
		{
			Target = _value;
		}

		public static implicit operator T(WeakReference<T> _ref)
		{
			return _ref.Get();
		}

		public static implicit operator WeakReference<T>(T _value)
		{
			return new WeakReference<T>(_value);
		}

		public override bool Equals(object obj)
		{
			return this == obj;
		}

		public static bool operator ==(WeakReference<T> f1, object f2)
		{
			if (object.ReferenceEquals(f1, f2))
			{
				return true;
			}
			if (f2 is WeakReference<T>)
			{
				return f1 == (WeakReference<T>)f2;
			}
			return false;
		}

		public static bool operator !=(WeakReference<T> f1, object f2)
		{
			return !(f1 == f2);
		}

		public static bool operator ==(object f1, WeakReference<T> f2)
		{
			return f2 == f1;
		}

		public static bool operator !=(object f1, WeakReference<T> f2)
		{
			return f2 != f1;
		}

		public static bool operator ==(WeakReference<T> f1, WeakReference<T> f2)
		{
			if (object.ReferenceEquals(f1, f2))
			{
				return true;
			}
			return Get(f1) == Get(f2);
		}

		public static bool operator !=(WeakReference<T> f1, WeakReference<T> f2)
		{
			return !(f1 == f2);
		}

		public static bool operator true(WeakReference<T> _ref)
		{
			return Exists(_ref);
		}

		public static bool operator false(WeakReference<T> _ref)
		{
			return !Exists(_ref);
		}

		public override int GetHashCode()
		{
			T val = Get();
			return (val == null) ? (-1) : val.GetHashCode();
		}
	}
}
