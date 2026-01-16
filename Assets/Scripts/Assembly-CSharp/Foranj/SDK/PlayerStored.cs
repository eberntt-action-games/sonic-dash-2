using System;
using JetBrains.Annotations;
using UnityEngine;

namespace Foranj.SDK
{
	public abstract class PlayerStored : MonoBehaviour, ISerializable<JsonObject>
	{
		[NonSerialized]
		[HideInInspector]
		public Player Player;

		public const string NameShort = "NameShort";

		public const string NameFull = "NameFull";

		public virtual string GetNameShort()
		{
			return GetType().GetStaticFieldValue<string>("NameShort");
		}

		public virtual string GetNameFull()
		{
			return GetType().GetStaticFieldValue<string>("NameFull");
		}

		public virtual bool CanSave()
		{
			return object.ReferenceEquals(Player.Active, Player);
		}

		public virtual void OnActivated()
		{
		}

		public virtual void OnDeactivated()
		{
		}

		[CanBeNull]
		public abstract JsonObject Serialize();

		public virtual void BeforeDeserialize()
		{
		}

		public abstract void Deserialize([CanBeNull] JsonObject _data);
	}
}
