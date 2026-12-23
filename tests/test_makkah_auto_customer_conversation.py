from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def read(path):
    return (ROOT / path).read_text(encoding="utf-8")


def test_makkah_auto_customer_has_face_and_conversation_arm_geometry():
    source = read("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
    for token in (
        "CreateCustomerFace(head.transform)",
        "Customer Eye Left",
        "Customer Eye Right",
        "Customer Mouth",
        "Customer Conversation Arm ",
        "customerArmRest[index, arm]",
    ):
        assert token in source


def test_customer_conversation_uses_npc_identity_and_mechanic_attention_focus():
    source = read("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
    identity = read("Assets/Scripts/World/MakkahAutoNpcIdentity.cs")
    behaviour = read("Assets/Scripts/World/MakkahAutoNpcBehaviour.cs")
    assert 'GetComponent<MakkahAutoNpcIdentity>().role' in source
    assert 'role != "son" && role != "owner" && role != "worker"' in source
    assert "SetInteractionFocus(customer)" in source
    assert "public void SetInteractionFocus(Transform target)" in behaviour


def test_conversation_plays_customer_gestures_and_restores_pose_afterwards():
    source = read("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
    assert "UpdateCustomerConversationAnimation(i)" in source
    assert "ResetCustomerConversationPose(i)" in source
    assert "customerHeads[index].localRotation = customerHeadRest[index]" in source
    assert "customerArms[index, arm].localRotation = customerArmRest[index, arm]" in source


def test_mechanic_focus_is_cleared_when_conversation_finishes():
    source = read("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
    assert "activeMechanic.SetInteractionFocus(null)" in source
    assert "activeMechanic = null;" in source
    assert "activeMechanicTransform = null;" in source
