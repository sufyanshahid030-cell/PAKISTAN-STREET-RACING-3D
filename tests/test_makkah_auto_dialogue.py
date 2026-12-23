from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def test_makkah_auto_counter_shows_timed_roman_urdu_dialogue():
    source = (ROOT / "Assets/Scripts/World/MakkahAutoCustomerQueue.cs").read_text(encoding="utf-8")
    assert "private static readonly string[] ConversationLines" in source
    for phrase in (
        "Assalam-o-Alaikum! Gaari ki LED upgrade karwani hai.",
        "Wa-Alaikum-Salaam! Ji, options aur fitting dono available hain.",
        "mere budget ke mutabiq package aur rate bata dein.",
        "final quote banate hain.",
    ):
        assert phrase in source
    assert "LIVE SHOP CONVERSATION" in source
    assert "Mathf.FloorToInt((5.5f - customerTalkRemaining[nearest]) / 1.1f)" in source
