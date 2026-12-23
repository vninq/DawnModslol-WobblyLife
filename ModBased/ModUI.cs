using DawnMods.PlayerHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using ImGuiNET;

namespace DawnMods.ModBased
{
    public abstract class ModUI : ModClass
    {
        public static List<ModUI> m_ModUIList { get; } = new();

        public abstract string Name  { get; }

        public ModUI()
        {
            m_ModUIList.Add(this);
        }

        public void LoadModUI()
        {
            ImGui.PushID(GetHashCode());
            if (ImGui.CollapsingHeader(Name))
            {
                DrawModUI();
            }
            ImGui.PopID();
        }

        public virtual void LoadMod() { }

        public abstract void DrawModUI();
        public abstract void UIUpdate();
        public abstract void UIRefersh();

        // unity functions
        public virtual void Awake() { }
        public virtual void Start() { }
        public virtual void Update() { }
        public virtual void OnEnable() { }
        public virtual void OnDisable() { }
        public virtual void OnDestroy() { }
    }
}
