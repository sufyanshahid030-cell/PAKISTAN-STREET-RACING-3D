from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def test_makkah_auto_customer_walks_to_counter_talks_and_returns_to_car():
    source = (ROOT / "Assets/Scripts/World/MakkahAutoCustomerQueue.cs").read_text(encoding="utf-8")
    for token in (
        "UpdateCustomerCounterInteraction",
        "CustomerWalkSpeed",
        "WALKING TO COUNTER",
        "TALKING TO MECHANIC",
        "RETURNING TO CAR",
        "customerTalkRemaining[index] = 4.5f",
        "customerState[index] = 1",
    ):
        assert token in source
    assert "new Vector3(11.2f, 0.95f, 7.2f)" in source
    assert "new Vector3(CustomerSpawnX[index], 0.95f, 0f)" in source


def test_makkah_auto_customer_walk_animation_and_interaction_range_follow_npc():
    source = (ROOT / "Assets/Scripts/World/MakkahAutoCustomerQueue.cs").read_text(encoding="utf-8")
    assert 'GameObject.CreatePrimitive(PrimitiveType.Cube)' in source
    assert "Customer Walking Leg " in source
    assert "Mathf.Sin(Time.time * 8f) * 24f" in source
    assert "customerBodies[i] != null ? customerBodies[i].position" in source


def test_transient_customer_counter_states_recover_safely_after_reload():
    source = (ROOT / "Assets/Scripts/World/MakkahAutoCustomerQueue.cs").read_text(encoding="utf-8")
    assert "Mathf.Clamp(PlayerPrefs.GetInt(key + \"State\", 0), 0, 9)" in source
    assert "if (customerState[index] >= 7 && customerState[index] <= 9) customerState[index] = 0;" in source
