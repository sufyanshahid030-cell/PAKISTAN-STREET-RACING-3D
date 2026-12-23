from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def read(path):
    return (ROOT / path).read_text(encoding="utf-8")


def test_shop_staff_duties_drive_visible_task_props_and_animation():
    behaviour = read("Assets/Scripts/World/MakkahAutoNpcBehaviour.cs")
    manager = read("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
    assert "RefreshDuty()" in behaviour
    assert "Duty Prop -" in behaviour
    assert "Inventory & customer help" in behaviour
    assert "Cleaning & display" in behaviour
    assert "behaviour.RefreshDuty()" in manager


def test_staff_shifts_are_persisted_and_affect_daily_payroll():
    manager = read("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
    assert 'Prefix + "OnDuty" + i' in manager
    assert 'Prefix + "OnDuty" + index' in manager
    assert "ToggleStaffShift" in manager
    assert "if (staffOnDuty[i]) dailyWages += staffWages[i]" in manager
    assert 'staffOnDuty[i] ? "ON" : "OFF"' in manager


def test_staff_duty_assignments_are_applied_to_employee_identity():
    manager = read("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
    identity = read("Assets/Scripts/World/MakkahAutoNpcIdentity.cs")
    assert "identity.assignedDuty = staffRoles[staffIndex]" in manager
    assert "identity.dailyWage = staffWages[staffIndex]" in manager
    assert "public string assignedDuty" in identity


def test_fitter_shift_and_shop_upgrade_change_customer_fitting_duration():
    manager = read("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
    queue = read("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
    assert "public float GetFittingDuration(float baseSeconds)" in manager
    assert "staffing * upgradeBonus" in manager
    assert "business.GetFittingDuration(baseDuration)" in queue


def test_saved_staff_duties_and_shift_states_load_before_payroll():
    manager = read("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
    duty_load = manager.index('staffRoles[i] = PlayerPrefs.GetString(Prefix + "Duty" + i')
    payroll = manager.index("ProcessPayroll();")
    assert duty_load < payroll
