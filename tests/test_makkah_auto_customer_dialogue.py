from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def test_makkah_auto_conversations_track_mechanic_per_customer():
    source = (ROOT / "Assets/Scripts/World/MakkahAutoCustomerQueue.cs").read_text(encoding="utf-8")
    assert "customerMechanics = new MakkahAutoNpcBehaviour[3]" in source
    assert "customerMechanics[customerIndex] == candidate" in source
    assert "customerMechanics[i] != null" in source
    assert "customerMechanics[customerIndex].SetInteractionFocus(customer)" in source


def test_makkah_auto_dialogue_uses_real_spawned_customer_and_mechanic_names():
    source = (ROOT / "Assets/Scripts/World/MakkahAutoCustomerQueue.cs").read_text(encoding="utf-8")
    assert "BuildConversationLine(nearest, line)" in source
    assert "Names[Mathf.Clamp(customerIndex" in source
    assert "identity.displayName" in source
    assert '"ALI: Assalam-o-Alaikum!' not in source
    assert '"MAHAD: Wa-Alaikum-Salaam!' not in source


def test_makkah_auto_mechanic_is_released_after_each_customer_conversation():
    source = (ROOT / "Assets/Scripts/World/MakkahAutoCustomerQueue.cs").read_text(encoding="utf-8")
    assert "customerMechanics[i].SetInteractionFocus(null)" in source
    assert "customerMechanics[i] = null;" in source
    assert 'customerMechanicNames[i] = "Shop Team";' in source
