using Framework.Managers;
using Gameplay.UI.Others.Buttons;
using HarmonyLib;
using UnityEngine;

namespace AutoRespawn
{
    public class DeadScreenWidgetListener : MonoBehaviour
    {
        private DeadScreenWidget dsw;
        private bool isRespawning = false;

        public void Awake()
        {
            dsw = GetComponent<DeadScreenWidget>();
            if (dsw == null)
            {
                DestroyImmediate(this);
                return;
            }
            dsw.DelayToAnimImage = 1f;
        }

        public void Update()
        {
            if (dsw != null && !isRespawning)
            {
                if (dsw.NormalGroup.alpha >= 1f)
                {
                    RespawnNow();
                }
            }
        }

        public void RespawnNow()
        {
            isRespawning = true;
            Core.Instance.StopAllCoroutines();
            Core.UI.Fade.Fade(true, 0.5f, 0f, delegate
            {
                Traverse t = Traverse.Create(dsw);
                t.Method("StopReverb").GetValue();
                t.Method("HideAll").GetValue();
                Core.Logic.Penitent.Respawn();
                Destroy(this);
            });
        }
    }
}
