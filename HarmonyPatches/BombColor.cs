using HarmonyLib;
using System;
using System.Reflection;
using Tweaks55.Util;
using UnityEngine;

namespace Tweaks55.HarmonyPatches {
	[HarmonyPatch]
	static class BombColor {
		internal static readonly Color defaultColor = Color.black.ColorWithAlpha(0);

		static readonly int _SimpleColor = Shader.PropertyToID("_SimpleColor");

		static Color? basegameBombColor = null;

		[HarmonyPriority(int.MaxValue)]
		static void Prefix(BombNoteController ____bombNotePrefab) {
			var material = ____bombNotePrefab.GetComponentInChildren<Renderer>(true)?.sharedMaterial;

			if(material == null)
				return;

			var isDefaultColor = Config.Instance.bombColor == defaultColor;

			if(isDefaultColor && basegameBombColor == null)
				return;

			basegameBombColor ??= material.GetColor(_SimpleColor);

			material.SetColor(_SimpleColor, isDefaultColor ? basegameBombColor.Value : Config.Instance.bombColor);

			if(isDefaultColor)
				basegameBombColor = null;
		}

		static MethodBase TargetMethod() => Resolver.GetMethod(nameof(BeatmapObjectsInstaller), "InstallBindings");
		static Exception Cleanup(Exception ex) => Plugin.PatchFailed(ex);
	}
}
