using JetBrains.Annotations;
using Player;
using SpellSystem;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class QuickSlot : MonoBehaviour
{
    public SlotItem[] slotItems;
    public int selectedIndex = -1;
    public PlayerController pc;

    private void Awake()
    {
        slotItems = GetComponentsInChildren<SlotItem>();
    }

    private void Start()
    {
        for (int i = 0; i < slotItems.Length; i++)
        {
            slotItems[i].InitIndex(i);
            slotItems[i].RefreshUI(false);
        }
    }

    public void Setup(PlayerController ctrl)
    {
        pc = ctrl;
        pc.quickSlot = this; // 反向注入：告诉 Player 它的快捷栏是谁

        // 重置所有格子
        for (int i = 0; i < slotItems.Length; i++)
        {
            slotItems[i].InitIndex(i);
            slotItems[i].sp = null;
            slotItems[i].RefreshUI(false);
        }
        selectedIndex = -1;
    }

    public void Cleanup()
    {
        pc = null;
    }

    public void SelectSlot(int index)
    {
        if (index < 0 || index >= slotItems.Length) return;

        if (selectedIndex == index)
        {
            selectedIndex = -1;
        }
        else
        {
            selectedIndex = index;
        }

        RefreshAllSlots();
    }

    public void AddSpell(Spell newSpell)
    {
        int targetIndex = -1;
        for (int i = 0; i < slotItems.Length; i++)
        {
            if (slotItems[i].sp == null)
            {
                targetIndex = i;
                break;
            }
        }

        if (targetIndex == -1)
        {
            if (selectedIndex != -1)
            {
                targetIndex = selectedIndex;
            }
            else
            {
                targetIndex = 0;
            }
        }

        slotItems[targetIndex].sp = newSpell;
        pc.AcquireNewSpell(targetIndex, newSpell);
        selectedIndex = targetIndex;

        RefreshAllSlots();
    }

    public bool CastSelectedSpell()
    {
        if (selectedIndex == -1) return false;

        SlotItem currentSlot = slotItems[selectedIndex];

        if (currentSlot.sp != null)
        {
            Vector3 clickPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            if (currentSlot.sp.Cast(clickPos, out bool isDepleted))
            {
                currentSlot.RefreshUI(true);
                if (isDepleted)
                {
                    currentSlot.sp = null;
                    pc.DisposeSpell(selectedIndex);
                    RefreshAllSlots();
                }
                return true;
            }
        }
        return false;
    }

    private void RefreshAllSlots()
    {
        for (int i = 0; i < slotItems.Length; i++)
        {
            bool isSelected = (i == selectedIndex);
            slotItems[i].RefreshUI(isSelected);
        }
    }
}
