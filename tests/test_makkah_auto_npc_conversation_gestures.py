from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def test_shop_npc_arms_are_cached_and_animate_when_customer_focus_is_active():
    source = (ROOT / "Assets/Scripts/World/MakkahAutoNpcBehaviour.cs").read_text(encoding="utf-8")
    assert "private Transform[] arms = new Transform[2];" in source
    assert 'part.name == "Arm" && armIndex < arms.Length' in source
    assert "focus != null" in source
    assert "Mathf.Sin(phase * 3.8f + i * Mathf.PI) * 18f" in source


def test_fitter_arm_animation_is_not_overridden_by_shop_conversation_gestures():
    source = (ROOT / "Assets/Scripts/World/MakkahAutoNpcBehaviour.cs").read_text(encoding="utf-8")
    assert "if (!fitter)" in source
    fitter = (ROOT / "Assets/Scripts/World/MakkahAutoFitterAnimation.cs").read_text(encoding="utf-8")
    assert "leftArm.localRotation" in fitter and "rightArm.localRotation" in fitter
