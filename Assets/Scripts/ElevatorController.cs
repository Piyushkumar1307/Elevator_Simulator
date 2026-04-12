using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class ElevatorController : MonoBehaviour
{
    public static event Action<string> OnGlobalLiftStatusChanged;

    public int currentFloor = 0;
    public float speed = 2f;

    public float[] floorYPositions = { -2.5f, 2.75f, 8f, 13.25f };

    [Header("Audio")]
    public AudioSource movementAudioSource;
    public AudioSource dingAudioSource;
    public AudioClip movementLoopClip;
    public AudioClip dingClip;

    private Queue<int> floorQueue = new Queue<int>();
    private HashSet<int> pendingFloors = new HashSet<int>();

    private bool isMoving = false;
    private Direction currentDirection = Direction.Idle;

    // 🔥 NEW: prevents instant reuse glitch
    private float lastStopTime = 0f;
    private float cooldown = 0.5f;

    private void Start()
    {
        currentFloor = GetClosestFloor();

        SetupAudioSources();
    }

    private void SetupAudioSources()
    {
        if (movementAudioSource == null)
            movementAudioSource = gameObject.AddComponent<AudioSource>();

        if (dingAudioSource == null)
            dingAudioSource = gameObject.AddComponent<AudioSource>();

        movementAudioSource.playOnAwake = false;
        movementAudioSource.loop = true;
        movementAudioSource.clip = movementLoopClip;

        dingAudioSource.playOnAwake = false;
        dingAudioSource.loop = false;
    }

    private int GetClosestFloor()
    {
        int closest = 0;
        float minDist = float.MaxValue;

        for (int i = 0; i < floorYPositions.Length; i++)
        {
            float dist = Mathf.Abs(transform.position.y - floorYPositions[i]);
            if (dist < minDist)
            {
                minDist = dist;
                closest = i;
            }
        }

        return closest;
    }

    // 🔥 MAIN ENTRY
    public void AddRequest(int floor, Direction requestDirection)
    {
        if (pendingFloors.Contains(floor))
        {
            Debug.Log($"⚠️ {name} already has Floor {floor} in queue");
            return;
        }

        Debug.Log($"📥 {name} RECEIVED REQUEST → Floor {floor}");

        pendingFloors.Add(floor);

        InsertRequestSmartly(floor);

        if (!isMoving)
            StartCoroutine(ProcessQueue());
    }

    // 🔥 SMART INSERT
    private void InsertRequestSmartly(int floor)
    {
        List<int> temp = new List<int>(floorQueue);
        temp.Add(floor);

        if (currentDirection == Direction.Up)
        {
            temp.Sort((a, b) => a.CompareTo(b));
        }
        else if (currentDirection == Direction.Down)
        {
            temp.Sort((a, b) => b.CompareTo(a));
        }
        else
        {
            temp.Sort((a, b) =>
                Mathf.Abs(a - currentFloor).CompareTo(Mathf.Abs(b - currentFloor)));
        }

        floorQueue = new Queue<int>(temp);

        Debug.Log($"📋 {name} QUEUE UPDATED → [{string.Join(",", temp)}]");
    }

    private IEnumerator ProcessQueue()
    {
        isMoving = true;
        StartMovementSound();

        Debug.Log($"🚀 {name} STARTED PROCESSING");

        while (floorQueue.Count > 0)
        {
            int targetFloor = floorQueue.Dequeue();

            yield return MoveToFloor(targetFloor);

            pendingFloors.Remove(targetFloor);

            // 🔥 small delay to stabilize state
            yield return new WaitForSeconds(0.2f);
        }

        currentDirection = Direction.Idle;
        isMoving = false;
        StopMovementSound();

        Debug.Log($"🟢 {name} NOW IDLE");
    }

    private IEnumerator MoveToFloor(int targetFloor)
    {
        int startFloor = currentFloor;

        if (targetFloor > currentFloor)
            currentDirection = Direction.Up;
        else if (targetFloor < currentFloor)
            currentDirection = Direction.Down;

        Debug.Log($"➡️ {name} MOVING from {currentFloor} → {targetFloor}");
        ReportGlobalStatus($"{name} moving from Floor {startFloor} to Floor {targetFloor}");

        float targetY = floorYPositions[targetFloor];
        Vector3 targetPos = new Vector3(transform.position.x, targetY, transform.position.z);

        while (Mathf.Abs(transform.position.y - targetY) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPos,
                speed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = targetPos;
        currentFloor = targetFloor;

        // 🔥 mark stop time
        lastStopTime = Time.time;

        PlayDingSound();

        Debug.Log($"🏁 {name} REACHED Floor {targetFloor}");
        ReportGlobalStatus($"{name} reached Floor {targetFloor}");
    }

    private void ReportGlobalStatus(string status)
    {
        OnGlobalLiftStatusChanged?.Invoke(status);
    }

    private void StartMovementSound()
    {
        if (movementAudioSource == null || movementLoopClip == null)
            return;

        movementAudioSource.clip = movementLoopClip;
        if (!movementAudioSource.isPlaying)
            movementAudioSource.Play();
    }

    private void StopMovementSound()
    {
        if (movementAudioSource == null)
            return;

        if (movementAudioSource.isPlaying)
            movementAudioSource.Stop();
    }

    private void PlayDingSound()
    {
        if (dingAudioSource == null || dingClip == null)
            return;

        dingAudioSource.PlayOneShot(dingClip);
    }

    // ----------------------------
    // 🔍 PUBLIC HELPERS
    // ----------------------------

    public bool IsIdle()
    {
        // 🔥 FIX: prevent instant reuse after reaching floor
        if (!isMoving && (Time.time - lastStopTime < cooldown))
        {
            return false;
        }

        return !isMoving;
    }

    public int GetCurrentFloor()
    {
        return currentFloor;
    }

    public Direction GetDirection()
    {
        return currentDirection;
    }

    public int GetQueueDepth()
    {
        return floorQueue.Count;
    }
}
