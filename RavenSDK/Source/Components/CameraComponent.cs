using System.Collections.Generic;
using System.Numerics;
using Raylib_cs;
using Camera = Raylib_cs.Camera3D;


namespace RavenSDK;

public enum CameraProjectionEnum
{
    Perspective = 0,
    Orthographic = 1,
}

public class CameraComponent : Component, IExecutable
{
    public Camera camera;

    public float FieldOfView
    {
        get => camera.FovY;
        set => camera.FovY = value;
    }

    public CameraProjectionEnum Projection
    {
        get => (CameraProjectionEnum)camera.Projection;
        set => camera.Projection = (CameraProjection)value;
    }

    public Vector3 LookTarget
    {
        get => camera.Target;
        set => camera.Target = value;
    }

    public Vector3 Up
    {
        get => camera.Up;
        set => camera.Up = value;
    }

    public CameraComponent()
    {
        camera = new Camera()
        {
            FovY = 40f,
            Position = Vector3.Zero,
            Projection = CameraProjection.Perspective,
            Target = Vector3.Zero,
            Up = Vector3.UnitY,
        };
    }

    public virtual void OnUpdate(float deltaTime)
    {
        camera.Position = Transform.Position;
    }

    public void SetAsRenderCamera()
    {
        if (Engine.Instance != null)
            Engine.Instance.RenderCamera = this;
    }
}