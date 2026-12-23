from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def test_shop_npc_exposes_interaction_state():
    source = (ROOT / "Assets/Scripts/World/MakkahAutoNpcBehaviour.cs").read_text(encoding="utf-8")
    assert "public bool IsInteracting { get { return focus != null; } }" in source


def test_makkah_auto_nameplate_shows_and_clears_customer_status():
    source = (ROOT / "Assets/Scripts/World/MakkahAutoNpcNameplate.cs").read_text(encoding="utf-8")
    assert "GetComponentInParent<MakkahAutoNpcBehaviour>()" in source
    assert 'baseLabel + "\\nWITH CUSTOMER"' in source
    assert "behaviour.IsInteracting" in source
    assert "label.text != desired" in source
