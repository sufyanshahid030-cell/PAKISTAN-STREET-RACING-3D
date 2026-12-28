using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class ProceduralCarVisual : MonoBehaviour
    {
        [SerializeField] private Color bodyColor = new Color(0.08f, 0.28f, 0.62f);
        private readonly List<Renderer> paintParts = new List<Renderer>();
        private readonly List<Renderer> wheelFinishParts = new List<Renderer>();
        private readonly List<Renderer> spoilerPaintParts = new List<Renderer>();
        private readonly List<Renderer> bodyKitPaintParts = new List<Renderer>();
        private readonly List<Renderer> glassParts = new List<Renderer>();
        private readonly List<Renderer> interiorSeatParts = new List<Renderer>();
        private readonly List<Renderer> interiorTrimParts = new List<Renderer>();
        private readonly List<Renderer> cabinLightParts = new List<Renderer>();
        private Transform interiorRoot;
        private static Material interiorMaterial;
        private static Material cabinLightMaterial;
        private Transform underglowRoot;
        private readonly List<Renderer> underglowRenderers = new List<Renderer>();
        private Transform exhaustRoot;
        private Transform bodyKitRoot;
        private Transform spoilerRoot;
        private TextMesh frontPlateText;
        private TextMesh rearPlateText;
        private float bodyWidth = 1.8f;
        private float bodyLength = 3.7f;
        private Transform visualRoot;
        private MaterialPropertyBlock colorBlock;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int LegacyColorId = Shader.PropertyToID("_Color");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private static Material bodyPaintMaterial;
        private static Material glassMaterial;
        private static Material rubberMaterial;
        private static Material alloyMaterial;
        private static Material headlampMaterial;
        private static Material tailLampMaterial;
        private static Material underglowMaterial;
        private string builtStyle = string.Empty;
        private float neonPulsePhase;
        private Transform steeringWheelVisual;
        private Transform gearLeverVisual;
        private TextMesh dashboardReadout;
        private TextMesh dashboardGaugeReadout;
        private TextMesh dashboardTemperatureReadout;
        private TextMesh dashboardWarningReadout;
        private Transform speedometerNeedle;
        private Transform tachometerNeedle;
        private Transform temperatureNeedle;
        private Renderer temperatureWarningLamp;
        private Renderer oilWarningLamp;
        private Renderer batteryWarningLamp;
        private Renderer fuelWarningLamp;
        private Renderer electricalWarningLamp;
        private ArcadeVehicleController drivingVehicle;
        private VehicleTransmissionController dashboardTransmission;

        private void Awake()
        {
            if (visualRoot == null)
            {
                Build(null);
                SetPaint(bodyColor);
            }
        }

        public Renderer[] GetPaintRenderers() => paintParts.ToArray();

        private void Update()
        {
            if (drivingVehicle == null) drivingVehicle = GetComponent<ArcadeVehicleController>();
            if (dashboardTransmission == null) dashboardTransmission = GetComponent<VehicleTransmissionController>();
            if (steeringWheelVisual != null && drivingVehicle != null)
            {
                Quaternion target = Quaternion.Euler(90f, 0f, -drivingVehicle.SteeringInput * 115f);
                steeringWheelVisual.localRotation = Quaternion.Slerp(steeringWheelVisual.localRotation, target,
                    1f - Mathf.Exp(-12f * Time.deltaTime));
            }
            if (gearLeverVisual != null && dashboardTransmission != null)
            {
                float gearOffset = dashboardTransmission.CurrentGear == -1 ? -0.045f :
                    dashboardTransmission.CurrentGear == 0 ? 0f : (dashboardTransmission.CurrentGear - 1) * 0.012f;
                Vector3 targetPosition = gearLeverVisual.localPosition;
                targetPosition.x = gearOffset;
                gearLeverVisual.localPosition = Vector3.Lerp(gearLeverVisual.localPosition, targetPosition,
                    1f - Mathf.Exp(-10f * Time.deltaTime));
            }
            UpdateDashboardReadout();
            if (underglowRenderers.Count == 0) return;
            neonPulsePhase += Time.deltaTime * 2.4f;
            float pulse = 1.55f + Mathf.Sin(neonPulsePhase) * 0.38f;
            Color glow = GarageCatalog.UnderglowColors[0];
            for (int i = 0; i < underglowRenderers.Count; i++)
            {
                Renderer renderer = underglowRenderers[i];
                if (renderer == null) continue;
                if (colorBlock == null) colorBlock = new MaterialPropertyBlock();
                renderer.GetPropertyBlock(colorBlock);
                Color current = colorBlock.GetColor(EmissionColorId);
                if (current.maxColorComponent <= 0.01f) continue;
                colorBlock.SetColor(EmissionColorId, (current / Mathf.Max(0.001f, current.maxColorComponent)) * pulse);
                renderer.SetPropertyBlock(colorBlock);
            }
        }

        private void UpdateDashboardReadout()
        {
            if (dashboardReadout == null || drivingVehicle == null) return;
            VehicleEngineController engineStatus = GetComponent<VehicleEngineController>();
            FuelTankController fuelStatus = GetComponent<FuelTankController>();
            VehicleConditionController condition = GetComponent<VehicleConditionController>();
            VehicleLightingController lamps = GetComponent<VehicleLightingController>();
            int speed = Mathf.RoundToInt(drivingVehicle.SpeedKph);
            string gear = dashboardTransmission == null ? "N" : dashboardTransmission.GearLabel;
            int rpm = dashboardTransmission == null ? 0 : Mathf.RoundToInt(dashboardTransmission.EngineRpm);
            float rpm01 = dashboardTransmission == null ? 0f :
                Mathf.Clamp01(dashboardTransmission.EngineRpm / Mathf.Max(1f, dashboardTransmission.RedlineRpm));
            float fuel = fuelStatus == null ? 100f : fuelStatus.Fuel01 * 100f;
            float battery = engineStatus == null ? 100f : engineStatus.BatteryChargePercent;
            float temperature = condition == null ? 25f : condition.EngineTemperatureC;
            float oil = condition == null ? 100f : condition.OilHealth;
            float coolant = condition == null ? 100f : condition.CoolantHealth;
            bool signalFlash = Mathf.Repeat(Time.time, 0.8f) < 0.4f;
            string left = lamps != null && (lamps.LeftIndicatorOn || lamps.HazardsOn) && signalFlash ? "<" : " ";
            string right = lamps != null && (lamps.RightIndicatorOn || lamps.HazardsOn) && signalFlash ? ">" : " ";
            string engineLabel = engineStatus == null ? "ENGINE --" : engineStatus.StatusLabel;
            string warning = condition != null && condition.IsOverheating ? "ENGINE OVERHEAT" :
                condition != null && oil < 15f ? "LOW ENGINE OIL" :
                condition != null && coolant < 20f ? "LOW COOLANT" :
                engineStatus != null && !string.IsNullOrEmpty(engineStatus.ElectricalWarning) ? engineStatus.ElectricalWarning :
                fuel < 12f ? "LOW FUEL" : battery < 18f ? "LOW BATTERY" : "";
            dashboardReadout.text = speed.ToString("000") + " km/h  " + gear + "\n" +
                rpm.ToString("0000") + " rpm  F:" + fuel.ToString("00") + "%\n" +
                "BAT:" + battery.ToString("00") + "%  " + engineLabel + "\n" +
                left + "  SIGNAL  " + right + (string.IsNullOrEmpty(warning) ? "" : "\n!" + warning);
            dashboardReadout.color = string.IsNullOrEmpty(warning)
                ? new Color(0.22f, 0.95f, 1f) : new Color(1f, 0.32f, 0.12f);
            if (dashboardGaugeReadout != null)
            {
                dashboardGaugeReadout.text = "RPM " + BuildGaugeBar(rpm01, 10) +
                    "  FUEL " + BuildGaugeBar(fuel / 100f, 5) + "\n" +
                    "BATT " + BuildGaugeBar(battery / 100f, 5) +
                    "  TEMP " + BuildGaugeBar(Mathf.InverseLerp(50f, 125f, temperature), 5) + "\n" +
                    "ODO " + drivingVehicle.OdometerKm.ToString("000000.0") + " km" +
                    "  TRIP " + drivingVehicle.TripDistanceKm.ToString("0.00") + " km";
                dashboardGaugeReadout.color = !string.IsNullOrEmpty(warning)
                    ? new Color(1f, 0.34f, 0.12f)
                    : rpm01 > 0.92f ? new Color(1f, 0.72f, 0.12f)
                    : new Color(0.18f, 0.88f, 0.62f);
            }
            if (speedometerNeedle != null)
                speedometerNeedle.localRotation = Quaternion.Euler(0f, 0f, -Mathf.Lerp(-130f, 130f, Mathf.Clamp01(speed / 240f)));
            if (tachometerNeedle != null)
                tachometerNeedle.localRotation = Quaternion.Euler(0f, 0f, -Mathf.Lerp(-130f, 130f, rpm01));
            if (temperatureNeedle != null)
                temperatureNeedle.localRotation = Quaternion.Euler(0f, 0f, -Mathf.Lerp(-130f, 130f, Mathf.InverseLerp(50f, 125f, temperature)));
            if (dashboardTemperatureReadout != null)
            {
                dashboardTemperatureReadout.text = "ENGINE TEMP  " + Mathf.RoundToInt(temperature) + " C";
                dashboardTemperatureReadout.color = condition != null && condition.IsOverheating
                    ? new Color(1f, 0.16f, 0.08f) : temperature >= 98f
                    ? new Color(1f, 0.68f, 0.12f) : new Color(0.28f, 0.9f, 0.72f);
            }
            SetWarningLamp(temperatureWarningLamp, condition != null && condition.IsOverheating);
            SetWarningLamp(oilWarningLamp, condition != null && oil < 15f);
            SetWarningLamp(batteryWarningLamp, battery < 18f);
            SetWarningLamp(fuelWarningLamp, fuel < 12f);
            SetWarningLamp(electricalWarningLamp, engineStatus != null && engineStatus.HasElectricalFault);
            if (dashboardWarningReadout != null)
            {
                string warnings = string.Empty;
                if (condition != null && condition.IsOverheating) warnings += "TEMP! ";
                if (condition != null && oil < 15f) warnings += "OIL! ";
                if (condition != null && coolant < 20f) warnings += "COOLANT! ";
                if (engineStatus != null && !string.IsNullOrEmpty(engineStatus.ElectricalWarning)) warnings += "ELEC! ";
                if (fuel < 12f) warnings += "FUEL! ";
                dashboardWarningReadout.text = string.IsNullOrEmpty(warnings) ? "SYSTEMS NORMAL" : warnings.Trim();
                dashboardWarningReadout.color = string.IsNullOrEmpty(warnings)
                    ? new Color(0.2f, 0.85f, 0.55f) : new Color(1f, 0.2f, 0.08f);
            }
        }

        private void SetWarningLamp(Renderer lamp, bool active)
        {
            if (lamp == null) return;
            Color color = active ? new Color(1f, 0.12f, 0.035f) : new Color(0.045f, 0.055f, 0.065f);
            SetRendererColor(lamp, color);
        }

        private static string BuildGaugeBar(float value, int segments)
        {
            int filled = Mathf.Clamp(Mathf.RoundToInt(Mathf.Clamp01(value) * segments), 0, segments);
            return "[" + new string('|', filled) + new string('.', segments - filled) + "]";
        }

        public void SetBodyKitStyle(int style)
        {
            if (visualRoot == null) return;
            for (int i = 0; i < bodyKitPaintParts.Count; i++) paintParts.Remove(bodyKitPaintParts[i]);
            bodyKitPaintParts.Clear();
            if (bodyKitRoot != null) DestroyObject(bodyKitRoot.gameObject);
            bodyKitRoot = new GameObject("Body Kit Style " + style).transform;
            bodyKitRoot.SetParent(visualRoot, false);
            Color trim = new Color(0.035f, 0.045f, 0.055f);
            if (style >= 1)
                CreateStylePart(bodyKitRoot, "Front Lower Lip", new Vector3(0f, -0.205f, bodyLength * 0.49f), new Vector3(bodyWidth * (style >= 2 ? 1.08f : 0.92f), 0.07f, 0.24f), trim);
            if (style >= 2)
            {
                CreateStylePart(bodyKitRoot, "Widebody Left", new Vector3(-bodyWidth * 0.54f, -0.015f, 0f), new Vector3(0.10f, 0.18f, bodyLength * 0.66f), bodyColor);
                CreateStylePart(bodyKitRoot, "Widebody Right", new Vector3(bodyWidth * 0.54f, -0.015f, 0f), new Vector3(0.10f, 0.18f, bodyLength * 0.66f), bodyColor);
            }
            if (style >= 3)
            {
                CreateStylePart(bodyKitRoot, "Rear Diffuser", new Vector3(0f, -0.205f, -bodyLength * 0.49f), new Vector3(bodyWidth * 0.88f, 0.08f, 0.26f), trim);
                CreateStylePart(bodyKitRoot, "Left Side Skirt Extension", new Vector3(-bodyWidth * 0.51f, -0.19f, 0f), new Vector3(0.13f, 0.10f, bodyLength * 0.58f), trim);
                CreateStylePart(bodyKitRoot, "Right Side Skirt Extension", new Vector3(bodyWidth * 0.51f, -0.19f, 0f), new Vector3(0.13f, 0.10f, bodyLength * 0.58f), trim);
            }
            if (style >= 4)
            {
                CreateStylePart(bodyKitRoot, "Rally Front Skid Plate", new Vector3(0f, -0.26f, bodyLength * 0.42f), new Vector3(bodyWidth * 0.70f, 0.045f, 0.34f), new Color(0.48f, 0.50f, 0.53f));
                CreateStylePart(bodyKitRoot, "Rally Rear Skid Plate", new Vector3(0f, -0.25f, -bodyLength * 0.42f), new Vector3(bodyWidth * 0.65f, 0.045f, 0.30f), new Color(0.48f, 0.50f, 0.53f));
            }
        }

        public void SetExhaustStyle(int style)
        {
            if (visualRoot == null) return;
            if (exhaustRoot != null) DestroyObject(exhaustRoot.gameObject);
            exhaustRoot = new GameObject("Exhaust Style " + style).transform;
            exhaustRoot.SetParent(visualRoot, false);
            if (style <= 0) return;
            int pipes = style == 1 ? 1 : style == 2 ? 2 : style == 3 ? 4 : 2;
            float spacing = style >= 3 ? 0.25f : 0.34f;
            for (int i = 0; i < pipes; i++)
            {
                float x = (i - (pipes - 1) * 0.5f) * spacing;
                GameObject pipe = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pipe.name = "Exhaust Tip " + (i + 1);
                pipe.transform.SetParent(exhaustRoot, false);
                pipe.transform.localPosition = new Vector3(x, -0.13f, -bodyLength * 0.515f);
                pipe.transform.localRotation = Quaternion.Euler(90f, 0f, style == 4 ? 8f : 0f);
                pipe.transform.localScale = new Vector3(0.105f, 0.13f, 0.105f);
                Renderer renderer = pipe.GetComponent<Renderer>();
                if (alloyMaterial != null) renderer.sharedMaterial = alloyMaterial;
                SetRendererColor(renderer, style == 4 ? new Color(0.28f, 0.32f, 0.38f) : new Color(0.62f, 0.65f, 0.68f));
                Collider collider = pipe.GetComponent<Collider>();
                if (collider != null) DestroyObject(collider);
            }
        }

        private Renderer CreateStylePart(Transform parent, string label, Vector3 position, Vector3 scale, Color color)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = label;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Renderer renderer = part.GetComponent<Renderer>();
            if (color == bodyColor && bodyPaintMaterial != null) renderer.sharedMaterial = bodyPaintMaterial;
            SetRendererColor(renderer, color);
            if (color == bodyColor) bodyKitPaintParts.Add(renderer);
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) DestroyObject(collider);
            return renderer;
        }

        public void SetInteriorStyle(int style)
        {
            Color[] seats =
            {
                new Color(0.055f, 0.065f, 0.075f), new Color(0.36f, 0.20f, 0.105f),
                new Color(0.12f, 0.025f, 0.035f), new Color(0.035f, 0.12f, 0.20f),
                new Color(0.66f, 0.59f, 0.46f)
            };
            Color[] trim =
            {
                new Color(0.075f, 0.085f, 0.095f), new Color(0.17f, 0.11f, 0.075f),
                new Color(0.045f, 0.045f, 0.052f), new Color(0.035f, 0.055f, 0.075f),
                new Color(0.22f, 0.20f, 0.17f)
            };
            Color seatColor = seats[Mathf.Clamp(style, 0, seats.Length - 1)];
            Color trimColor = trim[Mathf.Clamp(style, 0, trim.Length - 1)];
            for (int i = 0; i < interiorSeatParts.Count; i++)
                if (interiorSeatParts[i] != null) SetRendererColor(interiorSeatParts[i], seatColor);
            for (int i = 0; i < interiorTrimParts.Count; i++)
                if (interiorTrimParts[i] != null) SetRendererColor(interiorTrimParts[i], trimColor);
        }

        public void SetCabinLighting(Color color)
        {
            for (int i = 0; i < cabinLightParts.Count; i++)
            {
                Renderer renderer = cabinLightParts[i];
                if (renderer == null) continue;
                if (colorBlock == null) colorBlock = new MaterialPropertyBlock();
                renderer.GetPropertyBlock(colorBlock);
                colorBlock.SetColor(BaseColorId, color);
                colorBlock.SetColor(LegacyColorId, color);
                colorBlock.SetColor(EmissionColorId, color * 1.8f);
                renderer.SetPropertyBlock(colorBlock);
            }
        }

        private void CreateInteriorDetails(float width, float length, float cabinZ, float cabinLength, float cabinHeight)
        {
            if (interiorRoot != null) DestroyObject(interiorRoot.gameObject);
            interiorSeatParts.Clear();
            interiorTrimParts.Clear();
            cabinLightParts.Clear();
            interiorRoot = new GameObject("Visible Cabin Interior").transform;
            interiorRoot.SetParent(visualRoot, false);
            float seatY = 0.31f;
            float seatZ = cabinZ - length * cabinLength * 0.12f;
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * width * 0.22f;
                interiorSeatParts.Add(CreateInteriorPart("Front Seat Cushion", PrimitiveType.Cube,
                    new Vector3(x, seatY, seatZ), new Vector3(width * 0.25f, 0.12f, 0.34f), Color.black, true, false));
                interiorSeatParts.Add(CreateInteriorPart("Front Seat Backrest", PrimitiveType.Cube,
                    new Vector3(x, seatY + 0.22f, seatZ - 0.11f), new Vector3(width * 0.25f, 0.34f, 0.11f), Color.black, true, false));
                interiorSeatParts.Add(CreateInteriorPart("Front Headrest", PrimitiveType.Cube,
                    new Vector3(x, seatY + 0.43f, seatZ - 0.12f), new Vector3(width * 0.14f, 0.12f, 0.10f), Color.black, true, false));
                interiorSeatParts.Add(CreateInteriorPart("Rear Seat Cushion", PrimitiveType.Cube,
                    new Vector3(x, seatY, cabinZ - length * cabinLength * 0.34f), new Vector3(width * 0.25f, 0.10f, 0.28f), Color.black, true, false));
            }
            float dashZ = cabinZ + length * cabinLength * 0.36f;
            interiorTrimParts.Add(CreateInteriorPart("Full Dashboard", PrimitiveType.Cube,
                new Vector3(0f, 0.51f, dashZ), new Vector3(width * 0.69f, 0.13f, 0.22f), Color.black, false, true));
            interiorTrimParts.Add(CreateInteriorPart("Centre Console", PrimitiveType.Cube,
                new Vector3(0f, 0.37f, cabinZ + 0.08f), new Vector3(width * 0.20f, 0.13f, 0.52f), Color.black, false, true));
            interiorTrimParts.Add(CreateInteriorPart("Instrument Cluster", PrimitiveType.Cube,
                new Vector3(-width * 0.22f, 0.59f, dashZ + 0.055f), new Vector3(0.30f, 0.055f, 0.035f), new Color(0.015f, 0.025f, 0.035f), false, true));
            float clusterX = -width * 0.22f;
            float clusterY = 0.59f;
            float clusterZ = dashZ + 0.085f;
            speedometerNeedle = CreateInstrumentDial("Speedometer Dial", new Vector3(clusterX - 0.075f, clusterY, clusterZ), 0.060f, new Color(0.10f, 0.82f, 0.95f));
            tachometerNeedle = CreateInstrumentDial("Tachometer Dial", new Vector3(clusterX, clusterY, clusterZ), 0.060f, new Color(0.18f, 0.92f, 0.62f));
            temperatureNeedle = CreateInstrumentDial("Temperature Dial", new Vector3(clusterX + 0.075f, clusterY, clusterZ), 0.045f, new Color(1f, 0.55f, 0.12f));
            CreateInteriorPart("Steering Column", PrimitiveType.Cylinder,
                new Vector3(-width * 0.23f, 0.55f, dashZ - 0.03f), new Vector3(0.055f, 0.12f, 0.055f), new Color(0.10f, 0.11f, 0.12f), false, true).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            steeringWheelVisual = CreateInteriorPart("Steering Wheel Rim", PrimitiveType.Cylinder,
                new Vector3(-width * 0.23f, 0.58f, dashZ + 0.055f), new Vector3(0.24f, 0.025f, 0.24f), new Color(0.025f, 0.03f, 0.035f), false, true).transform;
            steeringWheelVisual.localRotation = Quaternion.Euler(90f, 0f, 0f);
            gearLeverVisual = CreateInteriorPart("Gear Lever", PrimitiveType.Cylinder,
                new Vector3(0f, 0.48f, cabinZ + 0.02f), new Vector3(0.035f, 0.11f, 0.035f), new Color(0.20f, 0.21f, 0.22f), false, true).transform;
            CreateInteriorPart("Gear Knob", PrimitiveType.Sphere,
                new Vector3(0f, 0.59f, cabinZ + 0.02f), Vector3.one * 0.09f, new Color(0.11f, 0.12f, 0.13f), false, true);
            Renderer ledScreen = CreateInteriorPart("HD Infotainment LED Screen", PrimitiveType.Cube,
                new Vector3(0f, 0.60f, dashZ + 0.07f), new Vector3(0.34f, 0.19f, 0.025f), new Color(0.025f, 0.12f, 0.18f), false, true);
            VehicleMediaCenter mediaCenter = GetComponent<VehicleMediaCenter>();
            if (mediaCenter == null) mediaCenter = gameObject.AddComponent<VehicleMediaCenter>();
            mediaCenter.ConfigureScreen(ledScreen);
            GameObject readoutObject = new GameObject("Live Dashboard Readout");
            readoutObject.transform.SetParent(interiorRoot, false);
            readoutObject.transform.localPosition = new Vector3(0f, 0.61f, dashZ + 0.088f);
            readoutObject.transform.localRotation = Quaternion.identity;
            dashboardReadout = readoutObject.AddComponent<TextMesh>();
            dashboardReadout.anchor = TextAnchor.MiddleCenter;
            dashboardReadout.alignment = TextAlignment.Center;
            dashboardReadout.fontSize = 42;
            dashboardReadout.characterSize = 0.018f;
            dashboardReadout.color = new Color(0.22f, 0.95f, 1f);
            dashboardReadout.text = "000 km/h\nN  0 rpm";
            GameObject gaugeObject = new GameObject("Live Gauge Bars");
            gaugeObject.transform.SetParent(interiorRoot, false);
            gaugeObject.transform.localPosition = new Vector3(0f, 0.48f, dashZ + 0.09f);
            dashboardGaugeReadout = gaugeObject.AddComponent<TextMesh>();
            dashboardGaugeReadout.anchor = TextAnchor.MiddleCenter;
            dashboardGaugeReadout.alignment = TextAlignment.Center;
            dashboardGaugeReadout.fontSize = 30;
            dashboardGaugeReadout.characterSize = 0.012f;
            dashboardGaugeReadout.color = new Color(0.18f, 0.88f, 0.62f);
            dashboardGaugeReadout.text = "RPM [..........]  FUEL [.....]";
            GameObject temperatureObject = new GameObject("Live Engine Temperature Gauge");
            temperatureObject.transform.SetParent(interiorRoot, false);
            temperatureObject.transform.localPosition = new Vector3(0f, 0.42f, dashZ + 0.09f);
            dashboardTemperatureReadout = temperatureObject.AddComponent<TextMesh>();
            dashboardTemperatureReadout.anchor = TextAnchor.MiddleCenter;
            dashboardTemperatureReadout.alignment = TextAlignment.Center;
            dashboardTemperatureReadout.fontSize = 32;
            dashboardTemperatureReadout.characterSize = 0.012f;
            dashboardTemperatureReadout.text = "ENGINE TEMP 25 C";
            GameObject warningObject = new GameObject("Instrument Warning Tell-tales");
            warningObject.transform.SetParent(interiorRoot, false);
            warningObject.transform.localPosition = new Vector3(0f, 0.35f, dashZ + 0.09f);
            dashboardWarningReadout = warningObject.AddComponent<TextMesh>();
            dashboardWarningReadout.anchor = TextAnchor.MiddleCenter;
            dashboardWarningReadout.alignment = TextAlignment.Center;
            dashboardWarningReadout.fontSize = 28;
            dashboardWarningReadout.characterSize = 0.011f;
            dashboardWarningReadout.text = "SYSTEMS NORMAL";
            float lampY = 0.315f;
            float lampZ = dashZ + 0.105f;
            temperatureWarningLamp = CreateInteriorPart("Temperature Warning Lamp", PrimitiveType.Sphere,
                new Vector3(clusterX - 0.075f, lampY, lampZ), Vector3.one * 0.018f,
                new Color(0.045f, 0.055f, 0.065f), false, false);
            oilWarningLamp = CreateInteriorPart("Oil Pressure Warning Lamp", PrimitiveType.Sphere,
                new Vector3(clusterX - 0.037f, lampY, lampZ), Vector3.one * 0.018f,
                new Color(0.045f, 0.055f, 0.065f), false, false);
            batteryWarningLamp = CreateInteriorPart("Battery Warning Lamp", PrimitiveType.Sphere,
                new Vector3(clusterX, lampY, lampZ), Vector3.one * 0.018f,
                new Color(0.045f, 0.055f, 0.065f), false, false);
            fuelWarningLamp = CreateInteriorPart("Fuel Warning Lamp", PrimitiveType.Sphere,
                new Vector3(clusterX + 0.037f, lampY, lampZ), Vector3.one * 0.018f,
                new Color(0.045f, 0.055f, 0.065f), false, false);
            electricalWarningLamp = CreateInteriorPart("Electrical Warning Lamp", PrimitiveType.Sphere,
                new Vector3(clusterX + 0.075f, lampY, lampZ), Vector3.one * 0.018f,
                new Color(0.045f, 0.055f, 0.065f), false, false);
            float lightY = 0.48f + cabinHeight * 0.49f - 0.045f;
            for (int side = -1; side <= 1; side += 2)
                cabinLightParts.Add(CreateInteriorPart("Cabin Ambient Light Strip", PrimitiveType.Cube,
                    new Vector3(side * width * 0.28f, lightY, cabinZ), new Vector3(0.025f, 0.018f, length * cabinLength * 0.58f),
                    new Color(0.08f, 0.42f, 0.95f), false, false));
            SetInteriorStyle(0);
            SetCabinLighting(new Color(0.08f, 0.42f, 0.95f));
        }

        private Transform CreateInstrumentDial(string label, Vector3 position, float radius, Color needleColor)
        {
            CreateInteriorPart(label + " Face", PrimitiveType.Cylinder, position,
                new Vector3(radius * 2f, 0.012f, radius * 2f), new Color(0.012f, 0.022f, 0.032f), false, true)
                .transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            for (int tick = 0; tick < 9; tick++)
            {
                float angle = Mathf.Lerp(-130f, 130f, tick / 8f) * Mathf.Deg2Rad;
                Vector3 tickPosition = position + new Vector3(Mathf.Sin(angle) * radius * 0.76f,
                    Mathf.Cos(angle) * radius * 0.76f, 0.012f);
                CreateInteriorPart(label + " Tick " + tick, PrimitiveType.Cube, tickPosition,
                    new Vector3(0.008f, 0.018f, 0.008f), tick == 8 ? new Color(1f, 0.22f, 0.10f) : new Color(0.72f, 0.82f, 0.88f), false, true);
            }
            GameObject pivot = new GameObject(label + " Needle Pivot");
            pivot.transform.SetParent(interiorRoot, false);
            pivot.transform.localPosition = position + new Vector3(0f, 0f, 0.025f);
            GameObject needle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            needle.name = label + " Live Needle";
            needle.transform.SetParent(pivot.transform, false);
            needle.transform.localPosition = new Vector3(0f, radius * 0.30f, 0f);
            needle.transform.localScale = new Vector3(0.012f, radius * 0.62f, 0.008f);
            Renderer needleRenderer = needle.GetComponent<Renderer>();
            if (needleRenderer != null) SetRendererColor(needleRenderer, needleColor);
            Collider needleCollider = needle.GetComponent<Collider>();
            if (needleCollider != null) DestroyObject(needleCollider);
            GameObject hub = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            hub.name = label + " Needle Hub";
            hub.transform.SetParent(interiorRoot, false);
            hub.transform.localPosition = position + new Vector3(0f, 0f, 0.035f);
            hub.transform.localScale = Vector3.one * 0.025f;
            Renderer hubRenderer = hub.GetComponent<Renderer>();
            if (hubRenderer != null) SetRendererColor(hubRenderer, new Color(0.82f, 0.86f, 0.90f));
            Collider hubCollider = hub.GetComponent<Collider>();
            if (hubCollider != null) DestroyObject(hubCollider);
            return pivot.transform;
        }

        private Renderer CreateInteriorPart(string label, PrimitiveType type, Vector3 position, Vector3 scale,
            Color color, bool seatPart, bool trimPart)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = label;
            part.transform.SetParent(interiorRoot, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Renderer renderer = part.GetComponent<Renderer>();
            if (interiorMaterial != null) renderer.sharedMaterial = interiorMaterial;
            SetRendererColor(renderer, color);
            if (trimPart) interiorTrimParts.Add(renderer);
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) DestroyObject(collider);
            return renderer;
        }

        public void SetWheelFinish(Color finish)
        {
            for (int i = 0; i < wheelFinishParts.Count; i++)
                if (wheelFinishParts[i] != null) SetRendererColor(wheelFinishParts[i], finish);
        }

        public void SetWindowTint(Color tint)
        {
            for (int i = 0; i < glassParts.Count; i++)
                if (glassParts[i] != null) SetRendererColor(glassParts[i], tint);
        }

        public void SetUnderglow(Color glow)
        {
            if (visualRoot == null) return;
            if (underglowRoot != null) DestroyObject(underglowRoot.gameObject);
            underglowRoot = null;
            underglowRenderers.Clear();
            if (glow.a <= 0.01f) return;
            underglowRoot = new GameObject("Underglow Lighting").transform;
            underglowRoot.SetParent(visualRoot, false);
            CreateUnderglowPart("Underglow Left", new Vector3(-bodyWidth * 0.47f, -0.235f, 0f), new Vector3(0.045f, 0.025f, bodyLength * 0.68f), glow);
            CreateUnderglowPart("Underglow Right", new Vector3(bodyWidth * 0.47f, -0.235f, 0f), new Vector3(0.045f, 0.025f, bodyLength * 0.68f), glow);
            CreateUnderglowPart("Underglow Front", new Vector3(0f, -0.235f, bodyLength * 0.47f), new Vector3(bodyWidth * 0.62f, 0.025f, 0.045f), glow);
            CreateUnderglowPart("Underglow Rear", new Vector3(0f, -0.235f, -bodyLength * 0.47f), new Vector3(bodyWidth * 0.62f, 0.025f, 0.045f), glow);
        }

        private void CreateUnderglowPart(string label, Vector3 position, Vector3 scale, Color glow)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = label;
            part.transform.SetParent(underglowRoot, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Renderer renderer = part.GetComponent<Renderer>();
            if (underglowMaterial != null) renderer.sharedMaterial = underglowMaterial;
            if (colorBlock == null) colorBlock = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(colorBlock);
            colorBlock.SetColor(BaseColorId, glow);
            colorBlock.SetColor(LegacyColorId, glow);
            colorBlock.SetColor(EmissionColorId, glow * 2.2f);
            renderer.SetPropertyBlock(colorBlock);
            underglowRenderers.Add(renderer);
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) DestroyObject(collider);
        }

        public void SetPlateText(string value)
        {
            string plate = SanitizePlate(value);
            if (frontPlateText != null) frontPlateText.text = plate;
            if (rearPlateText != null) rearPlateText.text = plate;
        }

        public void SetSpoilerStyle(int style)
        {
            if (visualRoot == null) return;
            for (int i = 0; i < spoilerPaintParts.Count; i++) paintParts.Remove(spoilerPaintParts[i]);
            spoilerPaintParts.Clear();
            if (spoilerRoot != null) DestroyObject(spoilerRoot.gameObject);
            spoilerRoot = new GameObject("Spoiler Style " + style).transform;
            spoilerRoot.SetParent(visualRoot, false);
            float rearZ = -bodyLength * 0.43f;
            Color trim = new Color(0.07f, 0.08f, 0.10f);
            if (style == 1)
                CreateSpoilerPart("Low Lip Spoiler", new Vector3(0f, 0.53f, rearZ), new Vector3(bodyWidth * 0.72f, 0.055f, 0.16f), bodyColor);
            else if (style == 2)
                CreateSpoilerPart("Ducktail Spoiler", new Vector3(0f, 0.57f, rearZ), new Vector3(bodyWidth * 0.78f, 0.11f, 0.20f), bodyColor);
            else if (style == 3 || style == 4)
            {
                float height = style == 3 ? 0.74f : 0.82f;
                float span = style == 3 ? 0.78f : 0.90f;
                CreateSpoilerPart("Spoiler Left Pedestal", new Vector3(-bodyWidth * 0.27f, height - 0.10f, rearZ), new Vector3(0.055f, 0.22f, 0.07f), trim);
                CreateSpoilerPart("Spoiler Right Pedestal", new Vector3(bodyWidth * 0.27f, height - 0.10f, rearZ), new Vector3(0.055f, 0.22f, 0.07f), trim);
                CreateSpoilerPart(style == 3 ? "GT Wing" : "Rally Wing", new Vector3(0f, height + 0.015f, rearZ), new Vector3(bodyWidth * span, 0.065f, style == 3 ? 0.24f : 0.28f), bodyColor);
                if (style == 4)
                {
                    CreateSpoilerPart("Rally Wing Endplate Left", new Vector3(-bodyWidth * 0.43f, height + 0.015f, rearZ), new Vector3(0.035f, 0.16f, 0.28f), trim);
                    CreateSpoilerPart("Rally Wing Endplate Right", new Vector3(bodyWidth * 0.43f, height + 0.015f, rearZ), new Vector3(0.035f, 0.16f, 0.28f), trim);
                }
            }
        }

        private Renderer CreateSpoilerPart(string label, Vector3 position, Vector3 scale, Color color)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = label;
            part.transform.SetParent(spoilerRoot, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Renderer renderer = part.GetComponent<Renderer>();
            if (bodyPaintMaterial != null) renderer.sharedMaterial = bodyPaintMaterial;
            SetRendererColor(renderer, color);
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) DestroyObject(collider);
            if (color == bodyColor)
            {
                paintParts.Add(renderer);
                spoilerPaintParts.Add(renderer);
            }
            return renderer;
        }

        private static string SanitizePlate(string value)
        {
            if (string.IsNullOrEmpty(value)) return "PSR 0001";
            System.Text.StringBuilder result = new System.Text.StringBuilder(8);
            for (int i = 0; i < value.Length && result.Length < 8; i++)
            {
                char ch = char.ToUpperInvariant(value[i]);
                if ((ch >= 'A' && ch <= 'Z') || (ch >= '0' && ch <= '9') || ch == ' ' || ch == '-') result.Append(ch);
            }
            return result.Length == 0 ? "PSR 0001" : result.ToString();
        }

        public void ApplyDefinition(VehicleDefinition definition, Color paint)
        {
            string key = definition == null ? "Street" : definition.displayName + "|" + definition.className;
            if (visualRoot == null || visualRoot.childCount == 0 || builtStyle != key)
                Build(definition);
            SetPaint(paint);
        }

        public void SetPaint(Color paint)
        {
            bodyColor = paint;
            for (int i = 0; i < paintParts.Count; i++)
                if (paintParts[i] != null) SetRendererColor(paintParts[i], paint);
            for (int i = 0; i < bodyKitPaintParts.Count; i++)
                if (bodyKitPaintParts[i] != null) SetRendererColor(bodyKitPaintParts[i], paint);
        }

        private void Build(VehicleDefinition definition)
        {
            EnsureSurfaceMaterials();
            if (visualRoot != null) DestroyObject(visualRoot.gameObject);
            string name = definition == null ? "Street" : definition.displayName;
            string type = definition == null ? "Street" : definition.className;
            builtStyle = name + "|" + type;

            bool pickup = Has(name, "Ravi Pickup", "Hilux Revo");
            bool van = Has(name, "Bolan", "N-Box");
            bool tallHatch = Has(name, "Wagon R", "Bolan", "N-Box");
            bool compactHatch = Has(name, "Mehran", "Alto", "Khyber", "Passo");
            bool suv = pickup || van || type.Contains("SUV") || type.Contains("Offroad") || Has(name, "Fortuner", "Land Cruiser", "Prado", "Vezel", "BR-V", "Jimny", "Vitara");
            bool hatch = Has(name, "Mehran", "Alto", "Cultus", "Swift", "Wagon R", "Khyber", "Passo", "Aqua", "Prius", "N-Box");
            bool sedan = Has(name, "Corolla", "Yaris", "Civic", "City", "Baleno", "Liana", "Accord");
            bool sport = type.Contains("Sport") || type.Contains("Super") || type.Contains("Hyper") || Has(name, "Swift", "Civic RS", "Civic X");
            // Named Pakistani-market profiles refine the shared procedural base without claiming exact OEM meshes.
            bool longSedan = Has(name, "Corolla", "Civic", "Accord", "City Aspire", "Yaris");
            float length = pickup ? 4.35f : (suv ? 4.05f : (longSedan ? 3.98f : (tallHatch ? 3.55f : (compactHatch ? 3.18f : (hatch ? 3.35f : (sedan ? 3.85f : 3.7f))))));
            float width = suv || pickup ? 1.92f : (compactHatch ? 1.58f : (tallHatch ? 1.66f : (hatch ? 1.68f : (longSedan ? 1.82f : 1.80f))));
            float cabinHeight = van ? 1.12f : (tallHatch ? 0.94f : (suv ? 0.92f : (compactHatch ? 0.60f : (hatch ? 0.68f : (sport ? 0.56f : 0.62f)))));
            float cabinLength = van ? 0.68f : (tallHatch ? 0.61f : (compactHatch ? 0.50f : (hatch ? 0.55f : (sport ? 0.42f : 0.48f))));
            float cabinZ = van || tallHatch ? -0.02f : (hatch ? -0.08f : -0.16f);
            bodyWidth = width;
            bodyLength = length;

            GameObject root = new GameObject("Car Visual - " + name);
            visualRoot = root.transform;
            visualRoot.SetParent(transform, false);
            paintParts.Clear();
            wheelFinishParts.Clear();
            spoilerPaintParts.Clear();
            glassParts.Clear();
            interiorSeatParts.Clear();
            interiorTrimParts.Clear();
            cabinLightParts.Clear();

            CreatePart("Lower Body", PrimitiveType.Cube, new Vector3(0f, 0.02f, 0f), new Vector3(width, 0.48f, length), bodyColor, true);
            CreatePart("Front Bonnet", PrimitiveType.Cube, new Vector3(0f, 0.31f, length * 0.34f), new Vector3(width * 0.91f, 0.13f, length * 0.25f), bodyColor, true);
            if (sedan || !hatch)
                CreatePart("Rear Deck", PrimitiveType.Cube, new Vector3(0f, 0.31f, -length * 0.39f), new Vector3(width * 0.88f, 0.12f, length * 0.17f), bodyColor, true);
            CreatePart("Upper Cabin", PrimitiveType.Cube, new Vector3(0f, 0.48f, cabinZ), new Vector3(width * 0.78f, cabinHeight, length * cabinLength), bodyColor, true);
            CreatePart("Front Windshield", PrimitiveType.Cube, new Vector3(0f, 0.72f, length * 0.16f), new Vector3(width * 0.70f, 0.035f, 0.48f), new Color(0.06f,0.13f,0.19f,0.58f), false);
            CreatePart("Rear Windshield", PrimitiveType.Cube, new Vector3(0f, 0.70f, -length * (hatch ? 0.30f : 0.36f)), new Vector3(width * 0.68f, 0.035f, 0.38f), new Color(0.06f,0.13f,0.19f), false);
            CreatePart("Roof Panel", PrimitiveType.Cube, new Vector3(0f, 0.48f + cabinHeight * 0.49f, cabinZ), new Vector3(width * 0.70f, 0.045f, length * cabinLength * 0.78f), bodyColor, true);
            CreatePart("Front Bumper", PrimitiveType.Cube, new Vector3(0f,-0.13f,length*0.49f), new Vector3(width*0.96f,0.18f,0.16f), new Color(0.11f,0.12f,0.14f), false);
            CreatePart("Rear Bumper", PrimitiveType.Cube, new Vector3(0f,-0.13f,-length*0.49f), new Vector3(width*0.96f,0.18f,0.16f), new Color(0.11f,0.12f,0.14f), false);

            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * width * 0.5f;
                CreatePart("Side Glass", PrimitiveType.Cube, new Vector3(x*0.79f,0.68f,cabinZ), new Vector3(0.025f,0.27f,length*cabinLength*0.72f), new Color(0.05f,0.12f,0.18f,0.58f), false);
                CreatePart("Window Pillar Front", PrimitiveType.Cube, new Vector3(x*0.79f,0.69f,cabinZ + length*cabinLength*0.34f), new Vector3(0.055f,0.31f,0.07f), bodyColor, true);
                CreatePart("Window Pillar Rear", PrimitiveType.Cube, new Vector3(x*0.79f,0.69f,cabinZ - length*cabinLength*0.34f), new Vector3(0.055f,0.31f,0.07f), bodyColor, true);
                CreatePart("Door Handle", PrimitiveType.Cube, new Vector3(x*0.91f,0.38f,cabinZ - 0.02f), new Vector3(0.035f,0.045f,0.16f), new Color(0.68f,0.70f,0.72f), false);
                CreatePart("Side Skirt", PrimitiveType.Cube, new Vector3(x*0.91f,-0.17f,0f), new Vector3(0.10f,0.12f,length*0.55f), new Color(0.09f,0.10f,0.12f), false);
                CreatePart("Side Mirror Mount", PrimitiveType.Cube, new Vector3(side*width*0.47f,0.48f,length*0.13f), new Vector3(0.07f,0.07f,0.12f), new Color(0.055f,0.06f,0.07f), false);
                CreatePart("Side Mirror", PrimitiveType.Cube, new Vector3(side*width*0.51f,0.53f,length*0.13f), new Vector3(0.13f,0.10f,0.19f), new Color(0.08f,0.09f,0.10f), false);
                CreatePart("Mirror Indicator", PrimitiveType.Cube, new Vector3(side*width*0.515f,0.535f,length*0.205f), new Vector3(0.025f,0.035f,0.055f), new Color(1f,0.62f,0.12f), false);
                CreatePart("Front Fender Side Indicator", PrimitiveType.Cube, new Vector3(side*width*0.505f,0.12f,length*0.25f), new Vector3(0.025f,0.07f,0.13f), new Color(1f,0.58f,0.08f), false);
                CreatePart("Headlamp", PrimitiveType.Cube, new Vector3(side*width*0.34f,0.03f,length*0.49f), new Vector3(sport?0.40f:0.30f,0.13f,0.04f), new Color(0.92f,0.9f,0.72f), false);
                CreatePart("Headlamp Inner LED", PrimitiveType.Cube, new Vector3(side*width*0.34f,0.045f,length*0.496f), new Vector3(sport?0.30f:0.22f,0.025f,0.012f), new Color(0.72f,0.9f,1f), false);
                CreatePart("Fog Lamp", PrimitiveType.Sphere, new Vector3(side*width*0.36f,-0.10f,length*0.495f), new Vector3(0.12f,0.10f,0.055f), new Color(0.95f,0.83f,0.48f), false);
                CreatePart("Tail Lamp", PrimitiveType.Cube, new Vector3(side*width*0.35f,0.03f,-length*0.49f), new Vector3(0.28f,0.14f,0.04f), new Color(0.72f,0.035f,0.025f), false);
                CreatePart("Rear Reflector", PrimitiveType.Cube, new Vector3(side*width*0.36f,-0.105f,-length*0.50f), new Vector3(0.16f,0.035f,0.025f), new Color(0.92f,0.12f,0.045f), false);
                CreateWheel(new Vector3(side*width*0.51f,-0.20f,length*0.32f), sport);
                CreateWheel(new Vector3(side*width*0.51f,-0.20f,-length*0.32f), sport);
            }

            float grilleWidth = Has(name,"Mehran","Alto","Cultus") ? 0.34f : (sport ? 0.48f : 0.38f);
            CreatePart("Front Grille", PrimitiveType.Cube, new Vector3(0f,-0.01f,length*0.505f), new Vector3(width*grilleWidth,0.12f,0.045f), new Color(0.025f,0.03f,0.04f), false);
            for (int bar = 0; bar < 3; bar++)
                CreatePart("Grille Slat " + bar, PrimitiveType.Cube,
                    new Vector3(0f,-0.055f + bar * 0.045f,length*0.512f),
                    new Vector3(width*grilleWidth*0.88f,0.012f,0.018f), new Color(0.42f,0.45f,0.48f), false);
            CreatePart("Front Number Plate", PrimitiveType.Cube, new Vector3(0f,-0.15f,length*0.515f),
                new Vector3(0.38f,0.10f,0.025f), new Color(0.88f,0.88f,0.82f), false);
            CreatePart("Rear Number Plate", PrimitiveType.Cube, new Vector3(0f,-0.12f,-length*0.515f),
                new Vector3(0.38f,0.10f,0.025f), new Color(0.88f,0.88f,0.82f), false);
            frontPlateText = CreatePlateText("Front Plate Registration", new Vector3(0f,-0.12f,length*0.531f), Quaternion.identity);
            rearPlateText = CreatePlateText("Rear Plate Registration", new Vector3(0f,-0.12f,-length*0.531f), Quaternion.Euler(0f,180f,0f));
            SetPlateText("PSR 0001");
            SetSpoilerStyle(sedan || sport ? 1 : 0);
            SetBodyKitStyle(0);
            SetExhaustStyle(0);
            if (pickup)
            {
                CreatePart("Pickup Bed Floor", PrimitiveType.Cube, new Vector3(0f,0.29f,-length*0.34f), new Vector3(width*0.82f,0.08f,length*0.27f), new Color(0.15f,0.16f,0.17f), false);
                CreatePart("Pickup Bed Left Rail", PrimitiveType.Cube, new Vector3(-width*0.40f,0.43f,-length*0.34f), new Vector3(0.08f,0.28f,length*0.27f), bodyColor, true);
                CreatePart("Pickup Bed Right Rail", PrimitiveType.Cube, new Vector3(width*0.40f,0.43f,-length*0.34f), new Vector3(0.08f,0.28f,length*0.27f), bodyColor, true);
            }
            if (van)
                CreatePart("Van Roof", PrimitiveType.Cube, new Vector3(0f,0.94f,-0.02f), new Vector3(width*0.82f,0.08f,length*0.58f), bodyColor, true);
            CreateInteriorDetails(width, length, cabinZ, cabinLength, cabinHeight);
            if (suv || pickup)
            {
                CreatePart("Roof Rail Left", PrimitiveType.Cube, new Vector3(-width*0.29f,0.48f+cabinHeight*0.55f,cabinZ),
                    new Vector3(0.055f,0.06f,length*cabinLength*0.72f), new Color(0.12f,0.13f,0.15f), false);
                CreatePart("Roof Rail Right", PrimitiveType.Cube, new Vector3(width*0.29f,0.48f+cabinHeight*0.55f,cabinZ),
                    new Vector3(0.055f,0.06f,length*cabinLength*0.72f), new Color(0.12f,0.13f,0.15f), false);
            }

            visualRoot.localPosition = Vector3.zero;
            visualRoot.localRotation = Quaternion.identity;
        }

        private TextMesh CreatePlateText(string label, Vector3 position, Quaternion rotation)
        {
            GameObject textObject = new GameObject(label);
            textObject.transform.SetParent(visualRoot, false);
            textObject.transform.localPosition = position;
            textObject.transform.localRotation = rotation;
            TextMesh text = textObject.AddComponent<TextMesh>();
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 42;
            text.characterSize = 0.012f;
            text.color = new Color(0.035f, 0.045f, 0.055f);
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return text;
        }

        private static bool Has(string value, params string[] terms)
        {
            for (int i = 0; i < terms.Length; i++)
                if (value.IndexOf(terms[i], System.StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }

        private void CreateWheel(Vector3 position, bool sporty)
        {
            GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = "Alloy Wheel";
            wheel.transform.SetParent(visualRoot, false);
            wheel.transform.localPosition = position;
            wheel.transform.localRotation = Quaternion.Euler(0f,0f,90f);
            wheel.transform.localScale = new Vector3(sporty?0.78f:0.70f,0.16f,sporty?0.78f:0.70f);
            Renderer renderer = wheel.GetComponent<Renderer>();
            if (rubberMaterial != null) renderer.sharedMaterial = rubberMaterial;
            SetRendererColor(renderer, new Color(0.025f,0.03f,0.04f));
            Collider collider = wheel.GetComponent<Collider>();
            if (collider != null) DestroyObject(collider);
            float outward = Mathf.Sign(position.x);
            CreatePart("Ventilated Brake Disc", PrimitiveType.Cylinder,
                position + new Vector3(outward * 0.087f, 0f, 0f),
                new Vector3(0.53f, 0.035f, 0.53f), new Color(0.24f, 0.27f, 0.30f), false);
            CreatePart("Sport Brake Caliper", PrimitiveType.Cube,
                position + new Vector3(outward * 0.11f, -0.13f, 0.035f),
                new Vector3(0.07f, 0.12f, 0.20f), sporty ? new Color(0.78f, 0.10f, 0.055f) : new Color(0.42f, 0.44f, 0.46f), false);
            wheelFinishParts.Add(CreatePart("Wheel Hub", PrimitiveType.Cylinder,
                position + new Vector3(outward * 0.115f,0f,0f),
                new Vector3(0.30f,0.17f,0.30f), new Color(0.48f,0.5f,0.53f), false));
        }

        private static void DestroyObject(UnityEngine.Object target)
        {
            if (target == null) return;
            if (Application.isPlaying) Destroy(target);
            else DestroyImmediate(target);
        }

        private void SetRendererColor(Renderer renderer, Color color)
        {
            if (renderer == null) return;
            if (colorBlock == null) colorBlock = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(colorBlock);
            colorBlock.SetColor(BaseColorId, color);
            colorBlock.SetColor(LegacyColorId, color);
            renderer.SetPropertyBlock(colorBlock);
        }

        private static void EnsureSurfaceMaterials()
        {
            if (bodyPaintMaterial != null) return;
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) return;
            bodyPaintMaterial = CreateSurfaceMaterial(shader, "PSR Vehicle Metallic Paint", 0.68f, 0.82f);
            glassMaterial = CreateSurfaceMaterial(shader, "PSR Vehicle Tinted Glass", 0.32f, 0.92f);
            ConfigureTransparentGlass(glassMaterial);
            rubberMaterial = CreateSurfaceMaterial(shader, "PSR Vehicle Tyre Rubber", 0.02f, 0.16f);
            alloyMaterial = CreateSurfaceMaterial(shader, "PSR Vehicle Machined Alloy", 0.88f, 0.78f);
            headlampMaterial = CreateSurfaceMaterial(shader, "PSR Vehicle Headlamp Lens", 0.28f, 0.9f);
            tailLampMaterial = CreateSurfaceMaterial(shader, "PSR Vehicle Tail Lamp Lens", 0.18f, 0.82f);
            underglowMaterial = CreateSurfaceMaterial(shader, "PSR Vehicle Underglow Emission", 0.05f, 0.95f);
            interiorMaterial = CreateSurfaceMaterial(shader, "PSR Cabin Interior", 0.12f, 0.35f);
            if (underglowMaterial != null && underglowMaterial.HasProperty("_EmissionColor")) { underglowMaterial.EnableKeyword("_EMISSION"); underglowMaterial.SetColor("_EmissionColor", Color.white * 2f); }
            SetEmission(headlampMaterial, new Color(1f, 0.82f, 0.48f), 0.8f);
            SetEmission(tailLampMaterial, new Color(1f, 0.018f, 0.008f), 0.45f);
        }

        private static void ConfigureTransparentGlass(Material material)
        {
            if (material == null) return;
            if (material.HasProperty("_Surface")) material.SetFloat("_Surface", 1f);
            if (material.HasProperty("_Blend")) material.SetFloat("_Blend", 0f);
            if (material.HasProperty("_SrcBlend")) material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            if (material.HasProperty("_DstBlend")) material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            if (material.HasProperty("_ZWrite")) material.SetFloat("_ZWrite", 0f);
            material.SetOverrideTag("RenderType", "Transparent");
            material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.DisableKeyword("_SURFACE_TYPE_OPAQUE");
        }

        private static Material CreateSurfaceMaterial(Shader shader, string materialName, float metallic, float smoothness)
        {
            Material material = new Material(shader);
            material.name = materialName;
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
            return material;
        }

        private static void SetEmission(Material material, Color color, float intensity)
        {
            if (material == null || !material.HasProperty("_EmissionColor")) return;
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * intensity);
        }

        private static Material ResolveSurfaceMaterial(string label, bool paintable)
        {
            if (paintable) return bodyPaintMaterial;
            if (label.IndexOf("Glass", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                label.IndexOf("Windshield", System.StringComparison.OrdinalIgnoreCase) >= 0)
                return glassMaterial;
            if (label.IndexOf("Headlamp", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                label.IndexOf("Fog Lamp", System.StringComparison.OrdinalIgnoreCase) >= 0)
                return headlampMaterial;
            if (label.IndexOf("Tail Lamp", System.StringComparison.OrdinalIgnoreCase) >= 0)
                return tailLampMaterial;
            if (label.IndexOf("Wheel Hub", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                label.IndexOf("Grille Slat", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                label.IndexOf("Door Handle", System.StringComparison.OrdinalIgnoreCase) >= 0)
                return alloyMaterial;
            return null;
        }

        private Renderer CreatePart(string label, PrimitiveType type, Vector3 position, Vector3 scale, Color color, bool paintable)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = label;
            part.transform.SetParent(visualRoot, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Renderer renderer = part.GetComponent<Renderer>();
            Material surface = ResolveSurfaceMaterial(label, paintable);
            if (surface != null) renderer.sharedMaterial = surface;
            SetRendererColor(renderer, color);
            if (paintable) paintParts.Add(renderer);
            if (label.IndexOf("Glass", System.StringComparison.OrdinalIgnoreCase) >= 0 || label.IndexOf("Windshield", System.StringComparison.OrdinalIgnoreCase) >= 0) glassParts.Add(renderer);
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) DestroyObject(collider);
            return renderer;
        }
    }
}