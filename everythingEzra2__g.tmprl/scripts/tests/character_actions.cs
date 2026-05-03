using Godot;
using Microsoft.VisualBasic;
using System;

public partial class character_actions : CharacterBody3D
{
	public const float Speed = 5.0f;
	public const float JumpVelocity = 6.5f;

	private Camera3D cam;

	// Get the gravity from the project settings to be synced with RigidBody nodes.
	public float gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();

	public override void _Ready()
	{
		base._Ready();

		cam = GetNode<Camera3D>("Camera3D");
	}

	public override void _PhysicsProcess(double delta) 
	{
		Vector3 velocity = Velocity;

		var input = new InputPayload {
			movementInputVector2 = Input.GetVector("avatar_move_left", "avatar_move_right", "avatar_move_up", "avatar_move_down"),
			lookInputVector2 = Input.GetVector("avatar_aim_left_gamepad", "avatar_aim_right_gamepad", "avatar_aim_up_gamepad", "avatar_aim_down_gamepad"),
								// ^ OR MOUSE AIM INPUT
			jumpQueued = Input.IsActionJustPressed("avatar_jump"),
			shootQueued = Input.IsActionJustPressed("avatar_shoot")
		};

		// Add the gravity.
		if (!IsOnFloor())
			velocity.Y -= gravity * (float)delta;

		// Handle Jump.
		if (Input.IsActionJustPressed("avatar_jump") && IsOnFloor())
			velocity.Y = JumpVelocity;

		Vector2 inputDir = Input.GetVector("avatar_move_left", "avatar_move_right", "avatar_move_up", "avatar_move_down");
		Vector3 direction = (cam.GlobalTransform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * Speed;
			velocity.Z = direction.Z * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
		}

		Velocity = velocity;
		// GetMousePositionOnClickPlane();
		LerpLook();
		MoveAndSlide();
		CameraFollowsPlayer();
	}

	public void LerpLook() 
	{
		Vector2 lookInput = Vector2.Zero;

		var look_dir_v2 = Input.GetVector("avatar_aim_left_gamepad", "avatar_aim_right_gamepad", "avatar_aim_up_gamepad", "avatar_aim_down_gamepad");
		if (look_dir_v2.Length() > 0) {
			lookInput = look_dir_v2;
		}

		var mouse_aim_dirV3 = GetMousePositionOnClickPlane();
		if (mouse_aim_dirV3 != Vector3.Zero) {
			var aimV3 = mouse_aim_dirV3 - GlobalPosition;
			var aimV2 = new Vector2(aimV3.X, aimV3.Z);
			lookInput = aimV2;
		}

		if (lookInput.Length() > 0) {
			var look_dir_rad = Mathf.Atan2(-lookInput.X, -lookInput.Y);
			var rot = Rotation;
			rot.Y = (float) Mathf.LerpAngle(Rotation.Y, look_dir_rad, 0.1);
			Rotation = rot;
		}


	}

	public void CameraFollowsPlayer() 
	{
		var gt = GlobalTransform;
		gt.Origin.Y += 4;
		gt.Origin.Z += 4;

		var camgt = cam.GlobalTransform;
		camgt.Origin = gt.Origin;
		cam.GlobalTransform = camgt;
	}

	#region INPUT CAPTURE
	private Vector3 GetMousePositionOnClickPlane()
	{
		if (!Input.IsActionPressed("avatar_aim_mouse")) {
			return Vector3.Zero;
		}
		var mousePosInCamera = GetViewport().GetMousePosition();
		var rayOrigin = cam.ProjectRayOrigin(mousePosInCamera);
		var rayDirection = rayOrigin + cam.ProjectRayNormal(mousePosInCamera) * 40;

		Vector3 intersection = RayPlaneIntersection(rayOrigin, rayDirection, Vector3.Up, new Vector3(0, GlobalTransform.Origin.Y, 0));

		// if (intersection != Vector3.Zero)
		// {
		// 	GD.Print("Intersection Point: " + intersection);
		// } else {
		// 	GD.Print("no intersect");
		// }

		return intersection;
	}

	private Vector3 RayPlaneIntersection(Vector3 rayOrigin, Vector3 rayDirection, Vector3 planeNormal, Vector3 planePoint)
    {
        float dot = rayDirection.Dot(planeNormal);
        if (Math.Abs(dot) > 0.0001f)
        {
            float t = planeNormal.Dot(planePoint - rayOrigin) / dot;
            if (t >= 0)
            {
                return rayOrigin + rayDirection * t;
            }
        }
        return Vector3.Zero; // No intersection
    }
	#endregion
}
