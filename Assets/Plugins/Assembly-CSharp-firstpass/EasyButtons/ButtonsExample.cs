using UnityEngine;

namespace EasyButtons
{
	public class ButtonsExample : MonoBehaviour
	{
		[Button]
		public void SayMyName()
		{
			Debug.Log(base.name);
		}

		[Button(ButtonMode.DisabledInPlayMode)]
		protected void SayHelloEditor()
		{
			Debug.Log("Hello from edit mode");
		}

		[Button(ButtonMode.EnabledInPlayMode)]
		private void SayHelloInRuntime()
		{
			Debug.Log("Hello from play mode");
		}

		[Button("Special Name")]
		private void TestButtonName()
		{
			Debug.Log("Hello from special name button");
		}

		[Button("Special Name Editor Only", ButtonMode.DisabledInPlayMode)]
		private void TestButtonNameEditorOnly()
		{
			Debug.Log("Hello from special name button for editor only");
		}

		[Button]
		private static void TestStaticMethod()
		{
			Debug.Log("Hello from static method");
		}
	}
}
