using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
public sealed class EquipmentAppearance : MonoBehaviour
{
    [SerializeField] private EquipmentManager equipment;
    private Animator animator;
    private SpriteRenderer body;
    private readonly List<AnimatorClipInfo> current = new(2);
    private readonly List<AnimatorClipInfo> next = new(2);
    [SerializeField, Tooltip("Slot order: Claw, Dagger, Armor, Greaves, Necklace, Boots")]
    private SpriteRenderer[] layers = new SpriteRenderer[6];

    [System.Serializable]
    private struct HairFrame
    {
        public Sprite pose;
        public Sprite hair;
        public Sprite rage;
        public Sprite navyFlash;
    }

    [SerializeField] private SpriteRenderer hairOverlay;
    [SerializeField] private HairFrame[] hairFrames = System.Array.Empty<HairFrame>();
    private readonly Dictionary<Sprite, HairFrame> hairByPose = new();
    private RageMode rageMode;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rageMode = GetComponent<RageMode>();
        body = GetComponent<SpriteRenderer>();
        foreach (var frame in hairFrames)
            if (frame.pose) hairByPose[frame.pose] = frame;
    }

    private bool IsBaseHairFlash()
    {
        var state = animator.GetCurrentAnimatorStateInfo(0);
        if (state.fullPathHash != PowerUpState.AnimationHash) return false;

        // Stop on the effect burst, even if it falls between two body frames.
        int frame = Mathf.FloorToInt(state.normalizedTime * 16f);
        return rageMode.IsCharging && frame % 2 == 1;
    }

    private void UpdateHair()
    {
        if (!hairOverlay) return;
        bool raging = rageMode && rageMode.IsActive;
        bool whiteHair = rageMode && rageMode.HasWhiteHair;
        bool flash = raging && IsBaseHairFlash();
        if (rageMode) rageMode.SetSilverFlash(flash);
        Sprite overlay = null;
        if ((raging || whiteHair) && body.enabled && body.sprite &&
            hairByPose.TryGetValue(body.sprite, out var frame))
        {
            // Navy is already on the body. Keep only the Rage horns and eyes over it.
            if (raging && !flash) overlay = frame.rage;
            else overlay = whiteHair ? frame.hair : frame.navyFlash;
        }

        hairOverlay.enabled = overlay != null;
        if (!overlay) return;
        hairOverlay.sprite = overlay;
        hairOverlay.color = body.color;
        hairOverlay.flipX = body.flipX;
        hairOverlay.flipY = body.flipY;
        hairOverlay.enabled = true;
    }

    private static float Seconds(AnimatorStateInfo state, AnimationClip clip)
    {
        float progress = state.loop ? Mathf.Repeat(state.normalizedTime, 1f) : Mathf.Clamp01(state.normalizedTime);
        return progress * clip.length;
    }

    private void LateUpdate()
    {
        UpdateHair();
        bool ready = false;
        AnimatorStateInfo from = default, to = default;
        for (int i = 0; i < layers.Length; i++)
        {
            var layer = layers[i];
            if (!layer) continue;
            var gear = equipment ? equipment.GetEquippedItem(i)?.data : null;
            if (!body.enabled || !body.sprite || !gear || !gear.animationSet || !gear.animationSet.HasFrames ||
                (i == (int)EquipmentType.Club && equipment.currentWeaponState != WeaponHandState.Blunt) ||
                (i == (int)EquipmentType.Spear && equipment.currentWeaponState != WeaponHandState.Sharp))
            {
                layer.enabled = false;
                continue;
            }

            if (!ready)
            {
                animator.GetCurrentAnimatorClipInfo(0, current);
                from = animator.GetCurrentAnimatorStateInfo(0);
                next.Clear();
                if (animator.IsInTransition(0))
                {
                    animator.GetNextAnimatorClipInfo(0, next);
                    to = animator.GetNextAnimatorStateInfo(0);
                }
                ready = true;
            }

            Sprite frame = null;
            float best = -1f;
            SelectFrame(gear.animationSet, current, from, ref best, ref frame);
            SelectFrame(gear.animationSet, next, to, ref best, ref frame);
            if (!frame)
            {
                layer.enabled = false;
                continue;
            }
            layer.enabled = true;
            layer.sprite = frame;
            layer.flipX = body.flipX;
            layer.flipY = body.flipY;
            layer.color = body.color * gear.overlayTint;
        }
    }

    private void SelectFrame(EquipmentAnimationSet set, List<AnimatorClipInfo> clips,
        AnimatorStateInfo state, ref float best, ref Sprite frame)
    {
        foreach (var info in clips)
        {
            if (info.weight < best || !info.clip) continue;
            if (!set.TryFrame(info.clip, body.sprite, Seconds(state, info.clip), out var match)) continue;
            frame = match;
            best = info.weight;
        }
    }

    private void OnDisable()
    {
        if (rageMode) rageMode.SetSilverFlash(false);
        if (hairOverlay) hairOverlay.enabled = false;
        foreach (var layer in layers)
            if (layer) layer.enabled = false;
    }
}
