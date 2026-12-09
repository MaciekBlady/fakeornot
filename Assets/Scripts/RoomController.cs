using UnityEngine;

public class RoomController : MonoBehaviour
{
    [SerializeField]
    private GameObject m_Door = null;

    private bool m_DoorOpen = false;

    public void SetDoorOpen(bool open)
    {
        m_DoorOpen = open;
        if(m_Door != null)
        {
            m_Door.SetActive(m_DoorOpen); 
        }
    }
}
