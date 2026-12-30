using UnityEngine;

// Stand in the Recycler and press R to turn all regular + metal trash into Juns.
// Unique items are recycled separately, with the button in the inventory pop-up.
public class Recycler : PlayerZone
{
    [SerializeField] KeyCode recycleKey = KeyCode.R;

    protected override void OnPlayerEnter()
    {
        player.AtRecycler = true;
        HUD.Show("Press R to recycle your trash");
    }

    protected override void OnPlayerExit()
    {
        player.AtRecycler = false;
    }

    void Update()
    {
        if (player == null || !player.CanAct || !Input.GetKeyDown(recycleKey)) return;

        int earned = player.Resources.ConvertTrashToJuns();
        HUD.Show(earned > 0 ? "Recycled your trash for " + earned + " Juns" : "You have no trash to recycle");
    }
}
