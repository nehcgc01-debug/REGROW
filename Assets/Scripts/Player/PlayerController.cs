using UnityEngine;
namespace Regrow {
 [RequireComponent(typeof(Rigidbody2D),typeof(CapsuleCollider2D),typeof(TraitManager))]
 public class PlayerController : MonoBehaviour {
  public Rigidbody2D Body {get;private set;}
  public TraitManager Traits {get;private set;}
  public bool Locked {get;private set;}
  public bool InWater {get;private set;}
  public bool Grounded {get;private set;}
  public bool IsClimbing {get;private set;}
  public bool lockMovement;
  public float speed=3.6f, jumpSpeed=11.5f;
  public float MoveInput {get;private set;}
  float coyote,buffer; bool held; CapsuleCollider2D capsule;
  public bool TestInput; public float TestMove; public bool TestJump,TestHold;
  void Awake(){ Body=GetComponent<Rigidbody2D>(); Traits=GetComponent<TraitManager>(); capsule=GetComponent<CapsuleCollider2D>(); }
  void Update(){
   Locked=lockMovement || GameManager.I.Busy;
   MoveInput=Locked?0:TestInput?TestMove:(Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow)?1:0)-(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow)?1:0);
   held=!Locked && (TestInput?TestHold:Input.GetKey(KeyCode.Space));
   bool jump=TestInput?TestJump:Input.GetKeyDown(KeyCode.Space); TestJump=false;
   buffer=jump&&!Locked?.13f:Mathf.Max(0,buffer-Time.deltaTime);
  }
  void FixedUpdate(){
   Grounded=Physics2D.BoxCast((Vector2)transform.position+Vector2.down*.46f,new Vector2(.58f,.08f),0,Vector2.down,.12f,1<<6);
   coyote=Grounded?.12f:Mathf.Max(0,coyote-Time.fixedDeltaTime);
   InWater=Physics2D.OverlapBox(transform.position,new Vector2(.5f,.8f),0,1<<8);
   bool nearWall=Physics2D.OverlapBox(transform.position,new Vector2(1.15f,.9f),0,1<<7);
   IsClimbing=!Locked && Traits.HasTrait(TraitType.Clinger) && nearWall && (Mathf.Abs(MoveInput)>.1f || held);
   if(Locked){Body.linearVelocity=Vector2.zero; Body.gravityScale=0; return;}
   Body.gravityScale=IsClimbing?0:InWater&&Traits.HasTrait(TraitType.Gills)?1.15f:3;
   Vector2 v=Body.linearVelocity;
   v.x=Mathf.MoveTowards(v.x,MoveInput*speed*(InWater?.8f:1), (Grounded?45:27)*Time.fixedDeltaTime);
   if(IsClimbing){v.y=4.5f; buffer=0;}
   else if(buffer>0 && (coyote>0 || InWater&&Traits.HasTrait(TraitType.Gills))){v.y=InWater?7:jumpSpeed; buffer=0; coyote=0; GameManager.I.Tone(440,.06f);}
   if(!Grounded && v.y<0 && held && Traits.HasTrait(TraitType.Glide)) v.y=Mathf.Max(v.y,-1.7f);
   Body.linearVelocity=v;
   if(transform.position.y<-9) GameManager.I.Respawn("The wind carries you back. Try holding SPACE as you fall.");
  }
  public void Teleport(Vector2 position){Body.position=position;transform.position=position;Body.linearVelocity=Vector2.zero;buffer=coyote=0;InWater=false;}
 }
}
