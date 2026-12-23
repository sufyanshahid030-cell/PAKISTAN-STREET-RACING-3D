from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]


def read(path):
    return (ROOT / path).read_text(encoding="utf-8")


class MakkahAutoStaffDutyBehaviourTests(unittest.TestCase):
    def test_shop_staff_duties_drive_visible_task_props_and_animation(self):
        behaviour = read("Assets/Scripts/World/MakkahAutoNpcBehaviour.cs")
        manager = read("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
        self.assertIn("RefreshDuty()", behaviour)
        self.assertIn("Duty Prop -", behaviour)
        self.assertIn("Inventory & customer help", behaviour)
        self.assertIn("Cleaning & display", behaviour)
        self.assertIn("behaviour.RefreshDuty()", manager)

    def test_staff_shifts_are_persisted_and_affect_daily_payroll(self):
        manager = read("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
        self.assertIn('Prefix + "OnDuty" + i', manager)
        self.assertIn('Prefix + "OnDuty" + index', manager)
        self.assertIn("ToggleStaffShift", manager)
        self.assertIn("if (staffOnDuty[i]) dailyWages += staffWages[i]", manager)
        self.assertIn('staffOnDuty[i] ? "ON" : "OFF"', manager)

    def test_staff_duty_assignments_are_applied_to_employee_identity(self):
        manager = read("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
        identity = read("Assets/Scripts/World/MakkahAutoNpcIdentity.cs")
        self.assertIn("identity.assignedDuty = staffRoles[staffIndex]", manager)
        self.assertIn("identity.dailyWage = staffWages[staffIndex]", manager)
        self.assertIn("public string assignedDuty", identity)

    def test_fitter_shift_and_shop_upgrade_change_customer_fitting_duration(self):
        manager = read("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
        queue = read("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
        self.assertIn("public float GetFittingDuration(float baseSeconds)", manager)
        self.assertIn("staffing * upgradeBonus", manager)
        self.assertIn("business.GetFittingDuration(baseDuration)", queue)


    def test_sales_staff_walk_to_customer_and_return_to_saved_work_station(self):
        behaviour = read("Assets/Scripts/World/MakkahAutoNpcBehaviour.cs")
        self.assertIn("interactionReturnPosition = transform.localPosition", behaviour)
        self.assertIn("Vector3.MoveTowards(transform.position, targetPosition, 1.8f * Time.deltaTime)", behaviour)
        self.assertIn("returningToStation = true", behaviour)
        self.assertIn("Vector3.MoveTowards(transform.localPosition, interactionReturnPosition", behaviour)
        self.assertIn("walkingToCustomer", behaviour)


    def test_customer_conversation_focus_cannot_be_overridden_by_player_proximity(self):
        behaviour = read("Assets/Scripts/World/MakkahAutoNpcBehaviour.cs")
        queue = read("Assets/Scripts/World/MakkahAutoCustomerQueue.cs")
        self.assertIn("customerConversationLocked", behaviour)
        self.assertIn("if (customerConversationLocked) return", behaviour)
        self.assertIn("SetCustomerConversationFocus(customer)", queue)
        self.assertIn("SetCustomerConversationFocus(null)", queue)

    def test_off_shift_staff_are_excluded_from_direct_player_interactions(self):
        shop = read("Assets/Scripts/World/MakkahAutoDecorationShop.cs")
        self.assertIn("!candidate.isOnDuty", shop)

    def test_saved_staff_duties_and_shift_states_load_before_payroll(self):
        manager = read("Assets/Scripts/World/MakkahAutoBusinessManager.cs")
        duty_load = manager.index('staffRoles[i] = PlayerPrefs.GetString(Prefix + "Duty" + i')
        payroll = manager.index("ProcessPayroll();")
        self.assertLess(duty_load, payroll)


if __name__ == "__main__":
    unittest.main()
