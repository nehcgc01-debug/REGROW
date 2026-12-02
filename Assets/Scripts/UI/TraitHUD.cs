using UnityEngine;
using UnityEngine.UI;

namespace Regrow
{
    public class TraitHUD : MonoBehaviour
    {
        public Text slots, region, notice, controls;
        public Text form;
        public RawImage portrait;
        public Image[] icons;
        float until;
        TraitManager observedTraits;
        TraitType? displayedForm;
        int displayedRegion = -1;
        readonly Sprite[] portraits = new Sprite[5];
        static readonly string[] PortraitNames = { "Bark", "Tide", "Amber", "Wind", "Seed" };

        void Update()
        {
            var gm = GameManager.I;
            if (!gm || !gm.player) return;
            var player = gm.player;
            if (!observedTraits)
            {
                observedTraits = player.Traits;
                observedTraits.Changed += ShowEquipment;
                ShowEquipment();
                ShowForm(player.ActiveForm);
            }
            if (displayedForm != player.ActiveForm) ShowForm(player.ActiveForm);
            float x = player.transform.position.x;
            int chapter = x < 62 ? 0 : x < 286 ? 1 : x < 519 ? 2 : 3;
            if (chapter != displayedRegion)
            {
                displayedRegion = chapter;
                region.text = chapter == 0 ? "Awakening" : chapter == 1 ? "Flooded Growth" :
                    chapter == 2 ? "The Withered Land" : "Flowering Meadow";
            }
            if (notice.text.Length > 0 && Time.unscaledTime > until) notice.text = "";
        }

        void ShowEquipment()
        {
            var equipped = observedTraits.GetEquippedTraits();
            slots.text = "Adaptations   " + equipped.Count + " / 2\n" +
                (equipped.Count > 0 ? equipped[0].displayName : "Waiting to grow") +
                (equipped.Count > 1 ? "  ·  " + equipped[1].displayName : "");
            if (icons == null) return;
            for (int i = 0; i < icons.Length; i++)
            {
                if (!icons[i]) continue;
                icons[i].enabled = i < equipped.Count;
                if (i < equipped.Count)
                {
                    icons[i].sprite = StorybookArt.TraitIcon(equipped[i].type);
                    icons[i].color = Color.white;
                }
            }
        }

        void ShowForm(TraitType? active)
        {
            displayedForm = active;
            if (portrait)
            {
                int index = active.HasValue ? (int)active.Value : 4;
                if (!portraits[index]) portraits[index] = Resources.Load<Sprite>("Warden/" + PortraitNames[index]);
                var source = portraits[index];
                portrait.enabled = source;
                if (source)
                {
                    var rect = source.rect;
                    var texture = source.texture;
                    portrait.texture = texture;
                    // These five front-facing drawings share framing. Crop around the
                    // face, headdress and clasp, using the same imported world texture.
                    portrait.uvRect = new Rect((rect.x + rect.width * .075f) / texture.width,
                        (rect.y + rect.height * .435f) / texture.height,
                        rect.width * .85f / texture.width, rect.height * .54f / texture.height);
                }
            }
            if (!form) return;
            switch (active)
            {
                case TraitType.Clinger: form.text = "LIVING BARK   /   VINE FORM"; break;
                case TraitType.Gills: form.text = "TIDEWATER   /   FIN FORM"; break;
                case TraitType.Shell: form.text = "AMBER THORNS   /   SHELL FORM"; break;
                case TraitType.Glide: form.text = "WIND SILK   /   WING FORM"; break;
                default: form.text = "SEED FORM"; break;
            }
            var definitions = LevelFactory.Definitions;
            form.color = active.HasValue && definitions != null && definitions[(int)active.Value]
                ? definitions[(int)active.Value].color : new Color(.72f, .83f, .71f);
        }

        public void Notice(string message)
        {
            notice.text = message;
            until = Time.unscaledTime + 4f;
        }

        void OnDestroy()
        {
            if (observedTraits) observedTraits.Changed -= ShowEquipment;
        }
    }
}
