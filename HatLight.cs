using PeterHan.PLib.Options;
using TUNING;
using UnityEngine;

namespace OniHatLights
{
    // Gives a Duplicant a Light2D that is on only while a skill hat is equipped (MinionResume) and
    // the hat symbol is drawn in the Duplicant's current animation frame. Animations that take the
    // hat off, or do not draw it, therefore switch the light off with no list of states to maintain.
    // While on, the light sits where the hat symbol is, so the glow comes from the head.
    public sealed class HatLight : KMonoBehaviour, IRenderEveryTick
    {
        // Half a cell up is the middle of the Duplicant's own cell. It is used when the hat cell is
        // solid, which is possible when a Duplicant crawls through a one-cell tunnel, and when the
        // animation is not being updated.
        private static readonly Vector2 BodyOffset = new Vector2(0f, 0.5f);

        private static readonly HashedString HatSymbol = "snapTo_hat";

        private KBatchedAnimController animController;
        private Light2D light;
        private MinionResume resume;
        private StaminaMonitor.Instance stamina;
        private HatLightsSettings settings;

        protected override void OnSpawn()
        {
            base.OnSpawn();
            animController = GetComponent<KBatchedAnimController>();
            resume = GetComponent<MinionResume>();
            // Duplicants shown on the start and printing pod screens are MinionIdentity objects with no
            // skills. They are not in a colony, so they get no light, and RenderEveryTick skips them.
            if (resume == null || animController == null)
            {
                return;
            }
            // ReadSettings gives null until the options file has been written once.
            settings = POptions.ReadSettings<HatLightsSettings>() ?? new HatLightsSettings();

            light = gameObject.AddOrGet<Light2D>();
            // Disabled first so the light does not register with the default range and lux.
            light.enabled = false;
            // Duplicants have no Operational component, but the light must not follow one if added.
            light.autoRespondToOperational = false;
        }

        public void RenderEveryTick(float dt)
        {
            if (light == null)
            {
                return;
            }
            if (!TryGetLightOffset(out Vector2 offset))
            {
                if (light.enabled)
                {
                    light.enabled = false;
                }
                return;
            }
            if (!light.enabled)
            {
                // Set up on every enable, not once in OnSpawn: a lux set there was read back as 1000,
                // but the light held 0 by its first enable, leaving an emitter that lit nothing.
                ConfigureLight();
                // The offset is set before enabling so that Light2D works out its cell from it.
                light.Offset = offset;
                light.enabled = true;
                light.FullRefresh();
            }
            else
            {
                light.Offset = offset;
                if (light.cachedCell != Grid.PosToCell(transform.GetPosition() + (Vector3)offset))
                {
                    // Light2D only follows cell changes of the Duplicant, not of the hat within it.
                    light.FullRefresh();
                }
            }
        }

        private void ConfigureLight()
        {
            light.shape = LightShape.Circle;
            light.Range = settings.Range;
            light.Lux = settings.Lux;
            light.Color = LIGHT2D.LIGHT_ORANGE;
            light.overlayColour = LIGHT2D.LIGHT_OVERLAY;
            light.drawOverlay = true;
        }

        private bool IsSleeping()
        {
            // The monitor may not exist yet when this component spawns, so it is found on first use.
            if (stamina == null)
            {
                stamina = gameObject.GetSMI<StaminaMonitor.Instance>();
            }
            return stamina != null && stamina.IsSleeping();
        }

        private bool TryGetLightOffset(out Vector2 offset)
        {
            offset = BodyOffset;
            if (string.IsNullOrWhiteSpace(resume.CurrentHat) || gameObject.HasTag(GameTags.Dead))
            {
                return false;
            }
            // The hat symbol is still reported as drawn while the Duplicant sleeps, and the light would
            // wake them: sleep is interrupted by the lux in the sleeper's cell.
            if (IsSleeping())
            {
                return false;
            }
            // An animation that is not on screen is not stepped, so its frame cannot be trusted. Judge
            // by the equipped hat alone, so that off-screen Duplicants still count as lit.
            if (!animController.IsVisible())
            {
                return true;
            }
            Matrix4x4 symbol = animController.GetSymbolTransform(HatSymbol, out bool inFrame);
            if (!inFrame || !animController.GetSymbolVisiblity(HatSymbol))
            {
                return false;
            }
            Vector3 head = (Vector3)symbol.GetColumn(3) - transform.GetPosition();
            Vector2 hatOffset = new Vector2(head.x, head.y);
            int hatCell = Grid.PosToCell(transform.GetPosition() + (Vector3)hatOffset);
            if (Grid.IsValidCell(hatCell) && !Grid.Solid[hatCell])
            {
                offset = hatOffset;
            }
            return true;
        }
    }
}
