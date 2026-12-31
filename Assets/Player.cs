using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Player : MonoBehaviour {

    CharacterController controller;
    float walkSpeed = 5f;
    float flySpeed = 10f;
    float jumpPower = 6f;
    float moveSpeed;

    Vector3 velocity = Vector3.zero;
    float gravity = -9.8f;

    bool flyToggle;

    Transform cameraTransform;
    float mouseSensitivityX = 4f;
    float mouseSensitivityY = 4f;
    float mouseRotationY = 0;
    
    // Start is called before the first frame update
    void Start() {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        
        flyToggle = false;
        controller = GetComponent<CharacterController>();
        moveSpeed = walkSpeed;
        cameraTransform = transform.GetChild(0).transform;
        Debug.Log(cameraTransform);
    }

    // Update is called once per frame
    void Update() {
        UpdateMovement();
        UpdateCameraMovement();

        RaycastHit hit;
        if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out hit,6f)) {
            if (Input.GetMouseButtonDown(0)) {
                Chunk chunk = hit.transform.GetComponent<Chunk>();
                if (chunk != null) {
                    Vector3 globalblockPos = hit.point + hit.normal * -0.01f;
                    Vector3Int globalblockPosInt = Vector3Int.FloorToInt(globalblockPos);
                    Debug.Log(globalblockPosInt);
                    Vector3Int chunkCoord = Vector3Int.FloorToInt(chunk.transform.position);
                    Vector3Int localBlockCoord = globalblockPosInt - chunkCoord;
                    chunk.SetBlock(localBlockCoord,BlockType.None);
                    chunk.ConstructMesh();
                }
            }else if (Input.GetMouseButtonDown(1)) {
                Chunk chunk = hit.transform.GetComponent<Chunk>();
                if (chunk != null) {
                    Vector3 globalblockPos = hit.point + hit.normal * 0.01f;
                    Vector3Int globalblockPosInt = Vector3Int.FloorToInt(globalblockPos);
                    Debug.Log(globalblockPosInt);
                    Vector3Int chunkCoord = Vector3Int.FloorToInt(chunk.transform.position);
                    Vector3Int localBlockCoord = globalblockPosInt - chunkCoord;
                    chunk.SetBlock(localBlockCoord,BlockType.Stone);
                    chunk.ConstructMesh();
                }
            }
            
        }
        
        
    }

    void UpdateMovement() {
        Vector3 inputDir = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
        Vector3 moveDir = transform.right * inputDir.x + transform.forward * inputDir.z;

        UpdateFlyToggle();
        
        if (flyToggle) {
            moveSpeed = flySpeed;
            velocity = Vector3.zero;
            if (Input.GetKey(KeyCode.Space)) {
                velocity.y = flySpeed * 0.5f;
            }

            if (Input.GetKey(KeyCode.LeftShift)) {
                velocity.y = -flySpeed * 0.5f;
            }
        }
        else {
            moveSpeed = walkSpeed;
            if (!controller.isGrounded) {
                velocity.y += gravity * Time.deltaTime;
            }
            else {
                velocity.y = -0.5f;
                if (Input.GetKey(KeyCode.Space) && controller.isGrounded) {
                    velocity.y = jumpPower;
                }
            }
        }
        
        controller.Move((velocity + moveDir * moveSpeed) * Time.deltaTime);
    }

    float lastJumped;
    void UpdateFlyToggle() {
        if (Input.GetKeyDown(KeyCode.Space)) {
            if (Time.time - lastJumped < 0.35f) {
                flyToggle = !flyToggle;
                Debug.Log("fly toggle is " + flyToggle);
            }

            lastJumped = Time.time;
        }
    }

    void UpdateCameraMovement() {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivityX;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivityY;
        
        transform.Rotate(Vector3.up * mouseX);

        mouseRotationY += mouseY;
        mouseRotationY = Mathf.Clamp(mouseRotationY,-90,90);

        cameraTransform.eulerAngles = new Vector3(-mouseRotationY, transform.eulerAngles.y, 0);
    }

    public Vector3 GetChunkCoord() {
        int x = Mathf.FloorToInt(transform.position.x / 16f) * 16;
        int z = Mathf.FloorToInt(transform.position.z / 16f) * 16;
        return new Vector3(x, 0, z);
    }
}
