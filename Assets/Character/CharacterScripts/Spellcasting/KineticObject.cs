using System;
using UnityEngine;

public class KineticObject : MonoBehaviour
{
    private Transform playerTransform;
    private PlayerInput input;

    private float moveSpeed;

    private float maxX;
    private float minX;
    private float maxY;

    private float maxZ;
    private float minZ;
    

    private Vector2 lastMousePosition;
    private Vector2 currentMousePosition;

    private Rigidbody rb;

    public Action OnDestroy;

    public void InitKineticObject(Transform playerTransform, PlayerInput input, float moveSpeed, float maxXDistance, float maxYDistance, float maxZDistance)
    {
        this.playerTransform = playerTransform;
        this.input = input;
        this.moveSpeed = moveSpeed;
        maxX = playerTransform.position.x + maxXDistance;
        minX = playerTransform.position.x - maxXDistance;
        maxY = maxYDistance;
        maxZ = playerTransform.position.z + maxZDistance;
        minZ = playerTransform.position.z - maxZDistance;
        lastMousePosition = input.MousePosition;
        rb = GetComponent<Rigidbody>();
        if (rb != null) 
        {
            rb.isKinematic = true;
        }

        Player.OnLockControls.Invoke(true);
    }

    private void Update()
    {
        if (input.LeftMouseButtonPressed) 
        {
            currentMousePosition = input.MousePosition;
            Vector2 diffMousePos = currentMousePosition - lastMousePosition;

            if (diffMousePos.x != 0 || diffMousePos.y != 0) 
            {
                Vector3 newPosition = new Vector3(playerTransform.position.x + diffMousePos.x, playerTransform.position.y + diffMousePos.y, playerTransform.position.z + diffMousePos.y);
                
                transform.Translate(newPosition * moveSpeed * Time.deltaTime);

                float newX = CheckXDistance();
                float newY = CheckYDistance();
                float newZ = CheckZDistance();

                transform.position = new Vector3(newX, newY, newZ);

                Vector3 lookPosition = new Vector3(transform.position.x, 0, transform.position.z);
                playerTransform.LookAt(lookPosition); 
            }

            lastMousePosition = currentMousePosition;
        }

        else
        {
            Player.OnLockControls.Invoke(false);
            if (rb != null)
            {
                rb.isKinematic = false;
            }
            OnDestroy?.Invoke();
            Destroy(this);
        }
    }

    private float CheckYDistance()
    {
        if (transform.position.y > maxY)
        {
            return maxY;
        }

        if (transform.position.y < 0f)
        {
            return 0f;
        }

        return transform.position.y;
    }

    private float CheckXDistance()
    {
        if (transform.position.x > maxX)
        {
            return maxX;
        }

        if (transform.position.x < minX)
        {
            return minX;
        }

        return transform.position.x;
    }

    private float CheckZDistance()
    {
        if (transform.position.z > maxZ)
        {
            return maxZ;
        }

        if (transform.position.z < minZ)
        {
            return minZ;
        }

        return transform.position.z;
    }
}
