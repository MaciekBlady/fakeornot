using System.Collections.Generic;
using UnityEngine;

public class PhoneNotificationController : MonoBehaviour
{
    [SerializeField]
    private PhoneNotification m_NotificationPrefab = null;

    [SerializeField]
    private int m_MaxNotifications = 3;

    private int m_NotificationsCount = 0;

    private Queue<NotificationConsequence> m_NotificationQueue = new Queue<NotificationConsequence>();
    

    void Start()
    {
        GameManager.Instance.OnNewNotificationRequested += HandleNotificatiopnSpawnRequested;
    }

    private void HandleNotificatiopnSpawnRequested(NotificationConsequence notificationData)
    {
        m_NotificationQueue.Enqueue(notificationData);
        TrySpawnNotification();
    }

    void TrySpawnNotification()
    {
        if(m_NotificationsCount >= m_MaxNotifications)
        {
            return;
        }

        if (m_NotificationQueue.Count == 0)
        {
            return;
        }
       
        NotificationConsequence notificationData = m_NotificationQueue.Dequeue();
        PhoneNotification notification = Instantiate<PhoneNotification>(
            m_NotificationPrefab, 
            Vector3.zero, 
            transform.rotation, 
            transform);

        if(notification == null)
        {
            Debug.LogError("Failed to create notification!");
            return;
        }

        notification.Initialize(notificationData);
        notification.OnClosed += HandleNotificationClosed;
        
        m_NotificationsCount++;
    }

    private void HandleNotificationClosed()
    {
        m_NotificationsCount--;
        TrySpawnNotification();
    }
}
