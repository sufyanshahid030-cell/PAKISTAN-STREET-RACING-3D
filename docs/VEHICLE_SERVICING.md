# Vehicle servicing and maintenance


## Vehicle-switch mileage isolation

The maintenance profile reads distance from the vehicle controller's authoritative odometer. During a garage vehicle change, the controller may already have loaded the newly selected vehicle's odometer before the condition component processes its selection change. The condition component now detects that transition first and skips the mileage/oil-wear delta for that frame; it then loads the new vehicle's saved condition profile and resets its odometer baseline. This prevents one vehicle's accumulated mileage from being charged as oil wear to the previously selected vehicle. Regression coverage was added. Garage switching and oil-wear behavior still require Unity Play Mode verification.
