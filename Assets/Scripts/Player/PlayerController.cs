using UnityEngine;

namespace Regrow
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D), typeof(TraitManager))]
    public class PlayerController : MonoBehaviour
    {
        const int GroundMask = 1 << 6;
        const int BarkMask = 1 << 7;
        const int WaterMask = 1 << 8;
        const int ThornMask = 1 << 9;

        public Rigidbody2D Body { get; private set; }
        public TraitManager Traits { get; private set; }
        public TraitType? ActiveForm { get; private set; }
        public bool Locked { get; private set; }
        public bool InWater { get; private set; }
        public bool Grounded { get; private set; }
        public bool IsClimbing { get; private set; }
        public float MoveInput { get; private set; }
        public bool lockMovement;
        public float speed = 3.6f, jumpSpeed = 11.5f;
        public bool TestInput, TestJump, TestHold;
        public float TestMove;

        float coyote, buffer;
        bool held;
        int equippedForms;

        void Awake()
        {
            Body = GetComponent<Rigidbody2D>();
            Traits = GetComponent<TraitManager>();
            Traits.Changed += OnEquipmentChanged;
            OnEquipmentChanged();
        }

        void OnDestroy()
        {
            if (Traits) Traits.Changed -= OnEquipmentChanged;
        }

        void OnEquipmentChanged()
        {
            equippedForms = 0;
            foreach (var trait in Traits.GetEquippedTraits()) equippedForms |= 1 << (int)trait.type;
            ReadMaterial();
        }

        bool CanBecome(TraitType type) => (equippedForms & (1 << (int)type)) != 0;

        void Update()
        {
            Locked = lockMovement || GameManager.I.Busy;
            float horizontal = TestInput ? TestMove : ((Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0) -
                (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0));
            MoveInput = Locked ? 0 : horizontal;
            held = !Locked && (TestInput ? TestHold : Input.GetKey(KeyCode.Space));
            bool jump = TestInput ? TestJump : Input.GetKeyDown(KeyCode.Space);
            TestJump = false;
            buffer = jump && !Locked ? .13f : Mathf.Max(0, buffer - Time.deltaTime);
        }

        void ReadMaterial()
        {
            Vector2 center = Body.position;
            var contact = new Vector2(.65f, .92f);
            InWater = Physics2D.OverlapBox(center, contact, 0, WaterMask);
            // The side vine overlaps thorns. With both traits the player can grab the vine,
            // while the equipped shell continues to grant protection in the hazard volume.
            if (CanBecome(TraitType.Clinger) &&
                Physics2D.OverlapBox(center, new Vector2(1.15f, .9f), 0, BarkMask))
                ActiveForm = TraitType.Clinger;
            else if (InWater && CanBecome(TraitType.Gills))
                ActiveForm = TraitType.Gills;
            else if (CanBecome(TraitType.Shell) && Physics2D.OverlapBox(center, contact, 0, ThornMask))
                ActiveForm = TraitType.Shell;
            else if (CanBecome(TraitType.Glide) && WindCurrent.Contains(center, contact))
                ActiveForm = TraitType.Glide;
            else
                ActiveForm = null;
        }

        void FixedUpdate()
        {
            Grounded = Physics2D.BoxCast(Body.position + Vector2.down * .46f,
                new Vector2(.58f, .08f), 0, Vector2.down, .12f, GroundMask);
            coyote = Grounded ? .12f : Mathf.Max(0, coyote - Time.fixedDeltaTime);
            ReadMaterial();
            IsClimbing = !Locked && ActiveForm == TraitType.Clinger && (Mathf.Abs(MoveInput) > .1f || held);
            if (Locked)
            {
                Body.linearVelocity = Vector2.zero;
                Body.gravityScale = 0;
                return;
            }

            bool swimming = ActiveForm == TraitType.Gills;
            float speedFactor = 1;
            switch (ActiveForm)
            {
                case TraitType.Gills: speedFactor = 1.25f; break;
                case TraitType.Shell: speedFactor = 1.20f; break;
                case TraitType.Glide: speedFactor = 1.15f; break;
            }
            Body.gravityScale = IsClimbing ? 0 : swimming ? 1.15f : 3;
            Vector2 velocity = Body.linearVelocity;
            velocity.x = Mathf.MoveTowards(velocity.x, MoveInput * speed * speedFactor,
                (Grounded ? 45 : 27) * Time.fixedDeltaTime);
            if (IsClimbing)
            {
                velocity.y = 4.5f;
                coyote = buffer = 0;
            }
            else if (buffer > 0 && (coyote > 0 || swimming))
            {
                velocity.y = swimming ? 7 : jumpSpeed;
                coyote = buffer = 0;
                GameManager.I.Tone(440, .06f);
            }

            // Contact catches a falling cape automatically; holding jump spreads its wings.
            if (!Grounded && velocity.y < 0 && ActiveForm == TraitType.Glide)
            {
                float fallLimit = held ? -1.7f : -3.4f;
                float gravityStep = Physics2D.gravity.y * Body.gravityScale * Time.fixedDeltaTime;
                velocity.y = Mathf.Max(velocity.y, fallLimit - gravityStep);
            }
            Body.linearVelocity = velocity;
            if (Body.position.y < -9)
            {
                string hint = "Jump from the glowing trail at the edge of the gap.";
                if (Body.position.x >= 475)
                    hint = Traits.HasTrait(TraitType.Glide)
                        ? "Jump from the last lip and hold Space through the wind silk."
                        : "Visit the violet seed for Glide before crossing the gap.";
                GameManager.I.Respawn(hint);
            }
        }

        public void Teleport(Vector2 position)
        {
            Body.position = position;
            transform.position = position;
            Body.linearVelocity = Vector2.zero;
            buffer = coyote = 0;
            ReadMaterial();
        }
    }
}
