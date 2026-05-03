using System;
using Godot;

public partial class InputCapture : Node3D
{
    public Vector2 movementInput { get; private set; }
    private Vector2 lookInput;

    public bool isPointAiming { get; private set; } = false;
    private bool jumpQueued = false;
    private bool shootQueued = false;

    private Plane clickPlane = new Plane(Vector3.Up, 3);

    private Camera3D cam;
	public override void _Ready()
	{
		base._Ready();
		cam = GetNode<Camera3D>("Camera3D");
	}

    public InputPayload ReadInputs(int tick) {
        InputPayload inputPayload = new InputPayload()
        {
            clientTick = tick,
            movementInputVector2 = movementInput,
            lookInputVector2 = ReadLookInput(),
            jumpQueued = popJumpQueue(),
            shootQueued = popShootQueue()
        };

        return inputPayload;
    }

    #region READ AND EMPTY QUEUES
    public bool popJumpQueue() {
        var jump = jumpQueued;
        jumpQueued = false;
        return jump;
    }
    public bool popShootQueue()
    {
        var shoot = shootQueued;
        shootQueued = false;
        return shoot;
    }
    public Vector2 ReadLookInput() 
    {
        if (isPointAiming)
        {
            var mousePositionOnClickPlane = GetMousePositionOnClickPlane();
            // Debug.DrawLine(transform.position, mousePositionOnClickPlane, new Color(1f, 0f, 0f, 0.2f), 5f);
            var aimV3 = mousePositionOnClickPlane - transform.position;
            var aimV2 = new Vector2(aimV3.x, aimV3.z);

            lookInput = aimV2;
        }
        
        return lookInput;
    }
    #endregion // end READ AND EMPTY QUEUES

	private Vector3 GetMousePositionOnClickPlane()
	{
		if (!Input.IsActionPressed("avatar_aim_mouse")) {
			return Vector3.Zero;
		}
		var mousePosInCamera = GetViewport().GetMousePosition();
		var rayOrigin = cam.ProjectRayOrigin(mousePosInCamera);
		var rayDirection = rayOrigin + cam.ProjectRayNormal(mousePosInCamera) * 40;

		Vector3 intersection = RayPlaneIntersection(rayOrigin, rayDirection, Vector3.Up, new Vector3(0, GlobalTransform.Origin.Y, 0));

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
    // private Vector3 GetMousePositionOnClickPlane()
    // {
    //     var camera = Camera.main;
    //     var mousePositionInCamera = Input.mousePosition;
    //     var pointRay = camera.ScreenPointToRay(mousePositionInCamera);

    //     Vector3 mousePositionOnClickPlane = Vector3.zero;
    //     if (clickPlane.Raycast(pointRay, out var distance))
    //     {
    //         mousePositionOnClickPlane = pointRay.GetPoint(distance);
    //     }
    //     return mousePositionOnClickPlane;
    // }

    #region INPUT CAPTURE
    public void HandleMovementInput(InputAction.CallbackContext context)
    {
        if (!IsOwner)
            return;

        if (context.performed)
        {
            movementInput = context.ReadValue<Vector2>();
        }
        if (context.canceled)
        {
            movementInput = Vector2.zero;
        }
    }

    public void HandleVector2AimInput(InputAction.CallbackContext context)
    {
        if (!IsOwner)
            return;

        if (context.performed)
        {
            lookInput = context.ReadValue<Vector2>();
        }
        if (context.canceled)
        {
            lookInput = Vector2.zero;
        }
    }

    public void HandleMouseAimInput(InputAction.CallbackContext context)
    {
        if (!IsOwner)
            return;

        if (context.performed)
        {
            isPointAiming = true;
        }
        if (context.canceled)
        {
            isPointAiming = false;
            lookInput = Vector2.zero;
        }
    }

    public void HandleJumpInput(InputAction.CallbackContext context)
    {
        if (!IsOwner)
            return;

        if (context.performed)
        {
            jumpQueued = true;
        }
    }

    public void HandleShootInput(InputAction.CallbackContext context)
    {
        if (!IsOwner)
            return;

        if (context.performed)
        {
            shootQueued = true;
        }
    }
    #endregion //end OWNER ONLY
}
