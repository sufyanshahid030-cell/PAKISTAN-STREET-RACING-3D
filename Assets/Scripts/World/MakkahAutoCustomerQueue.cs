using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Creates a small visible customer queue outside the Makkah Auto showroom.</summary>
    public sealed class MakkahAutoCustomerQueue : MonoBehaviour
    {
        private static readonly string[] Names = { "Customer - Ali", "Customer - Bilal", "Customer - Usman" };
        private static readonly string[] Cars = { "Customer Car - Sedan", "Customer Car - Hatchback", "Customer Car - SUV" };
        private static readonly Color[] Paint = {
            new Color(0.12f, 0.28f, 0.62f), new Color(0.68f, 0.16f, 0.10f), new Color(0.16f, 0.18f, 0.20f)
        };
        private Transform queueRoot;
        private readonly int[] customerState = new int[3];
        private readonly int[] customerPackage = { 0, 2, 4 };
        private readonly int[] customerQuote = { 10300, 21500, 13800 };
        private readonly bool[] customerSaleRecorded = new bool[3];
        private readonly int[] receiptNumber = new int[3];
        private readonly int[] receiptAmount = new int[3];
        private readonly int[] receiptPackage = new int[3];
        private const string ReceiptSequenceKey = "PSR_MakkahAuto_ReceiptSequence";
        private const string ReceiptHistoryPrefix = "PSR_MakkahAuto_ReceiptHistory_";
        private const int ReceiptHistoryCapacity = 30;
        private readonly float[] serviceRemaining = new float[3];
        private readonly float[] serviceTotal = new float[3];
        private readonly int[] vehicleRouteStep = new int[3];
        private readonly int[] fittingBayIndex = { -1, -1, -1 };
        private static readonly float[] FittingBayX = { 2.5f, 9.5f };
        private readonly float[] customerTalkRemaining = new float[3];
        private readonly Transform[] customerBodies = new Transform[3];
        private readonly Transform[,] customerLegs = new Transform[3, 2];
        private readonly Transform[,] customerArms = new Transform[3, 2];
        private readonly Quaternion[,] customerArmRest = new Quaternion[3, 2];
        private readonly Transform[] customerHeads = new Transform[3];
        private readonly Quaternion[] customerHeadRest = new Quaternion[3];
        private readonly MakkahAutoNpcBehaviour[] customerMechanics = new MakkahAutoNpcBehaviour[3];
        private readonly string[] customerMechanicNames = { "Shop Team", "Shop Team", "Shop Team" };
        private float conversationPhase;
        private const float CustomerWalkSpeed = 1.65f;
        private const float VehicleDriveSpeed = 4.2f;
        private static readonly float[] CustomerSpawnX = { -11f, 0f, 11f };
        private Vector2 serviceScroll;
        private int reputation;
        private int shopRevenue;
        private readonly TextMesh[] customerLabels = new TextMesh[3];
        private MakkahAutoFitterAnimation[] fitters;
        private bool fittersWorking;
        private readonly Vector3[] fitterRestPositions = new Vector3[2];
        private bool fitterPositionsCached;
        private bool fittersAtVehicle;
        private const string SavePrefix = "PSR_MakkahAuto_Customer_";
        private static readonly string[] PackageNames =
        {
            "LED / HID Light Set", "Seat Covers + Floor Mats", "Android HD Panel",
            "Ambient Cabin Lighting", "Spoiler + Exterior Trim", "Full Interior + Exterior"
        };
        private static readonly string[] ConversationLines =
        {
            "Assalam-o-Alaikum! Gaari ki decoration karwani hai.",
            "Wa-Alaikum-Salaam! Ji, options aur fitting dono available hain.",
            "Mere budget ke mutabiq package aur rate bata dein.",
            "Bilkul! Package aur fitting time samjha deta hoon.",
            "Theek hai, quote dekh kar order confirm karta hoon."
        };

        public int ActiveCustomerJobs
        {
            get
            {
                int count = 0;
                for (int i = 0; i < customerState.Length; i++) if (customerState[i] == 2 || customerState[i] == 3 || customerState[i] == 5 || (customerState[i] == 6 && vehicleRouteStep[i] < 1)) count++;
                return count;
            }
        }

        private void Start()
        {
            reputation = PlayerPrefs.GetInt("PSR_MakkahAuto_CustomerReputation", 0);
            shopRevenue = PlayerPrefs.GetInt("PSR_MakkahAuto_CustomerRevenue", 0);
            fitters = FindObjectsOfType<MakkahAutoFitterAnimation>();
            if (queueRoot != null) return;
            GameObject root = new GameObject("Makkah Auto Customer Queue - Railway Road");
            queueRoot = root.transform;
            queueRoot.SetParent(transform, false);
            queueRoot.localPosition = new Vector3(0f, 0f, -13.4f);

            for (int i = 0; i < Names.Length; i++)
            {
                float x = -11f + i * 11f;
                CreateCustomer(i, x);
                CreateCustomerCar(i, x, -3.4f);
                CreateQueueMarker(i, x, -1.0f);
                RestoreCustomer(i);
            }
            RefreshFitterActivity();
        }

        private void Update()
        {
            for (int i = 0; i < customerState.Length; i++)
            {
                if (customerState[i] == 7 || customerState[i] == 9)
                {
                    UpdateCustomerCounterInteraction(i);
                    continue;
                }
                if (customerState[i] == 8)
                {
                    UpdateCustomerConversationAnimation(i);
                    customerTalkRemaining[i] -= Time.deltaTime;
                    if (customerTalkRemaining[i] <= 0f)
                    {
                        customerTalkRemaining[i] = 0f;
                        customerState[i] = 9;
                        if (customerMechanics[i] != null) customerMechanics[i].SetCustomerConversationFocus(null);
                        customerMechanics[i] = null;
                        customerMechanicNames[i] = "Shop Team";
                        ResetCustomerConversationPose(i);
                        SaveCustomer(i);
                    }
                    continue;
                }
                if (customerState[i] == 5 || customerState[i] == 6)
                {
                    UpdateCustomerVehicleRoute(i);
                    continue;
                }
                if (customerState[i] != 2) continue;
                MakkahAutoBusinessManager business = GetComponent<MakkahAutoBusinessManager>();
                int availableFitters = business != null ? business.ActiveFitterCount : 2;
                int jobOrder = 0;
                for (int earlier = 0; earlier < i; earlier++) if (customerState[earlier] == 2) jobOrder++;
                if (jobOrder >= availableFitters) continue;
                serviceRemaining[i] -= Time.deltaTime;
                UpdateDecorationInstallProgress(i);
                if (serviceRemaining[i] <= 0f)
                {
                    serviceRemaining[i] = 0f;
                    UpdateDecorationInstallProgress(i);
                    customerState[i] = 3;
                    SaveCustomer(i);
                }
            }
            RefreshFitterActivity();
            UpdateFitterPositions();
        }

        private void RefreshFitterActivity()
        {
            bool shouldWork = false;
            for (int i = 0; i < customerState.Length; i++)
                if (customerState[i] == 2) { shouldWork = true; break; }
            fittersWorking = shouldWork;
            if (fitters == null || fitters.Length == 0)
                fitters = FindObjectsOfType<MakkahAutoFitterAnimation>();
            for (int i = 0; i < fitters.Length; i++)
                if (fitters[i] != null) fitters[i].SetWorking(fittersWorking);
            if (!shouldWork) RestoreFitterPositions();
        }

        private void OnGUI()
        {
            Transform player = FindPlayer();
            if (player == null || queueRoot == null) return;
            int nearest = -1;
            float best = 5.0f;
            for (int i = 0; i < Names.Length; i++)
            {
                float d = Vector3.Distance(player.position, customerBodies[i] != null ? customerBodies[i].position : queueRoot.TransformPoint(new Vector3(-11f + i * 11f, 0.95f, 0f)));
                if (d < best) { best = d; nearest = i; }
            }
            if (nearest < 0) return;
            GUILayout.BeginArea(new Rect(18f, Screen.height * 0.25f, Mathf.Min(390f, Screen.width - 36f), Screen.height * 0.55f), GUI.skin.box);
            serviceScroll = GUILayout.BeginScrollView(serviceScroll);
            GUILayout.Label("MAKKAH AUTO - CUSTOMER DESK");
            GUILayout.Label(Names[nearest].Replace("Customer - ", "") + " | " + StateLabel(customerState[nearest]));
            GUILayout.Label("Package: " + PackageNames[Mathf.Clamp(receiptPackage[nearest], 0, PackageNames.Length - 1)]);
            GUILayout.Label("Workshop bays: " + (GetComponent<MakkahAutoBusinessManager>() != null ? GetComponent<MakkahAutoBusinessManager>().ActiveFitterCount : 2) + " fitter(s) available");
            GUILayout.Label("Customer offer: Rs " + customerQuote[nearest]);
            GUILayout.Label("Shop reputation: " + reputation + " reviews");
            GUILayout.Label("Customer service revenue: Rs " + shopRevenue);
            if (customerState[nearest] == 0)
            {
                GUILayout.Label("Customer apni gaari ki decoration karwana chahta hai.");
                if (GUILayout.Button("ORDER DISCUSS / QUOTE ACCEPT"))
                {
                    customerState[nearest] = 7;
                    SaveCustomer(nearest);
                }
            }
            else if (customerState[nearest] == 1)
            {
                if (GUILayout.Button("NEGOTIATE RATE (-Rs 500)"))
                {
                    customerQuote[nearest] = Mathf.Max(5000, customerQuote[nearest] - 500);
                    SaveCustomer(nearest);
                }
                if (GUILayout.Button("ACCEPT ORDER & START FITTING"))
                {
                    MakkahAutoBusinessManager business = GetComponent<MakkahAutoBusinessManager>();
                    int activeJobs = 0;
                    for (int job = 0; job < customerState.Length; job++)
                        if (job != nearest && (customerState[job] == 2 || customerState[job] == 5)) activeJobs++;
                    int fitterCapacity = business != null ? business.ActiveFitterCount : 2;
                    int freeBay = FindFreeFittingBay(nearest);
                    MakkahAutoDecorationShop playerShop = GetComponent<MakkahAutoDecorationShop>();
                    if ((playerShop != null && playerShop.IsFitting) || fitterCapacity <= activeJobs || freeBay < 0)
                    {
                        GUILayout.Label("Workshop busy hai. Fitter ya fitting bay free hone ka intezar karein.");
                    }
                    else if (business != null && !business.TryReservePackage(customerPackage[nearest]))
                    {
                        GUILayout.Label("Selected package stock khatam hai. Business office se restock karein.");
                    }
                    else
                    {
                        fittingBayIndex[nearest] = freeBay;
                        customerState[nearest] = 5;
                        vehicleRouteStep[nearest] = 0;
                        SaveCustomer(nearest);
                    }
                }
            }
            else if (customerState[nearest] == 2)
            {
                GUILayout.Label("Fitting Bay " + (fittingBayIndex[nearest] + 1) + " | " + (fittingBayIndex[nearest] == 0 ? "Left" : "Right"));
                GUILayout.Label("Assigned fitters: " + (GetComponent<MakkahAutoBusinessManager>() != null ? GetComponent<MakkahAutoBusinessManager>().ActiveFitterCount : 2));
                GUILayout.Label("Remaining: " + Mathf.CeilToInt(serviceRemaining[nearest]) + " sec");
                GUILayout.Label("Parts installed: " + GetInstalledDecorationPartCount(nearest) + " / " + GetDecorationPartCount(nearest));
            }
            else if (customerState[nearest] == 3)
            {
                GUILayout.Label("Customer ki gaari ready hai. Delivery confirm karein.");
                if (GUILayout.Button("DELIVER CAR & RECEIVE REVIEW"))
                {
                    customerState[nearest] = 6;
                    vehicleRouteStep[nearest] = 0;
                    SaveCustomer(nearest);
                }
            }
            else if (customerState[nearest] == 7)
            {
                GUILayout.Label("Customer counter par aa kar mechanic se baat kar raha hai...");
            }
            else if (customerState[nearest] == 8)
            {
                int line = Mathf.Clamp(Mathf.FloorToInt((5.5f - customerTalkRemaining[nearest]) / 1.1f), 0, ConversationLines.Length - 1);
                GUILayout.Label("LIVE SHOP CONVERSATION - " + (line + 1) + "/" + ConversationLines.Length);
                GUILayout.Label(BuildConversationLine(nearest, line), GUI.skin.box);
                GUILayout.Label("Mechanic aur customer package, rate aur fitting time discuss kar rahe hain.");
            }
            else if (customerState[nearest] == 9)
            {
                GUILayout.Label("Customer apni gaari ke paas wapas ja raha hai...");
            }
            else if (customerState[nearest] == 5)
            {
                GUILayout.Label("Customer car workshop ke fitting bay mein enter kar rahi hai...");
            }
            else if (customerState[nearest] == 6)
            {
                GUILayout.Label("Decoration complete. Customer car Railway Road par exit kar rahi hai...");
            }
            else if (customerState[nearest] == 4)
            {
                int receiptTotal = Mathf.Max(0, receiptAmount[nearest]);
                int partsAmount = Mathf.RoundToInt(receiptTotal * 0.65f);
                int fittingAmount = receiptTotal - partsAmount;
                GUILayout.Label("MAKKAH AUTO - PAYMENT RECEIPT", GUI.skin.box);
                GUILayout.Label("Receipt: MA-" + Mathf.Max(1, receiptNumber[nearest]).ToString("000000"));
                GUILayout.Label("Customer: " + Names[nearest].Replace("Customer - ", ""));
                GUILayout.Label("Package: " + PackageNames[customerPackage[nearest]]);
                GUILayout.Label("Decoration parts: Rs " + partsAmount);
                GUILayout.Label("Fitting / labour: Rs " + fittingAmount);
                GUILayout.Label("Discount / tax: Rs 0");
                GUILayout.Label("TOTAL PAID: Rs " + receiptTotal, GUI.skin.box);
                GUILayout.Label("Payment status: RECEIVED");
                GUILayout.Label("Delivery status: COMPLETED");
                GUILayout.Label("Review recorded | Shop reputation: " + reputation);
                if (GUILayout.Button("NEXT CUSTOMER ORDER"))
                    StartNextCustomerOrder(nearest);
            }
            int latestReceipt = Mathf.Max(0, PlayerPrefs.GetInt(ReceiptSequenceKey, 0));
            if (latestReceipt > 0)
            {
                GUILayout.Label("RECENT DELIVERY RECEIPTS", GUI.skin.box);
                int firstReceipt = Mathf.Max(1, latestReceipt - 4);
                for (int receipt = latestReceipt; receipt >= firstReceipt; receipt--)
                {
                    string historyKey = ReceiptHistoryPrefix + (receipt % ReceiptHistoryCapacity);
                    if (PlayerPrefs.GetInt(historyKey + "Number", 0) != receipt) continue;
                    int historyPackage = Mathf.Clamp(PlayerPrefs.GetInt(historyKey + "Package", 0), 0, PackageNames.Length - 1);
                    GUILayout.Label("MA-" + receipt.ToString("000000") + " | " + PlayerPrefs.GetString(historyKey + "Customer", "Customer") + " | " + PackageNames[historyPackage] + " | Rs " + PlayerPrefs.GetInt(historyKey + "Amount", 0));
                }
            }
            GUILayout.Label("Completed customer jobs: " + PlayerPrefs.GetInt("PSR_MakkahAuto_CustomerJobs", 0));
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        private void StartNextCustomerOrder(int index)
        {
            if (index < 0 || index >= customerState.Length || customerState[index] != 4) return;
            Transform car = queueRoot != null ? queueRoot.Find(Cars[index]) : null;
            if (car != null)
            {
                Transform oldPackage = car.Find("Customer Decoration Package " + customerPackage[index]);
                if (oldPackage != null) Destroy(oldPackage.gameObject);
            }
            customerPackage[index] = (customerPackage[index] + 1) % PackageNames.Length;
            customerQuote[index] = 7500 + customerPackage[index] * 2400 + index * 1300;
            serviceRemaining[index] = 0f;
            serviceTotal[index] = 0f;
            customerSaleRecorded[index] = false;
            receiptNumber[index] = 0;
            receiptAmount[index] = 0;
            receiptPackage[index] = customerPackage[index];
            customerState[index] = 0;
            vehicleRouteStep[index] = 0;
            if (car != null)
            {
                car.gameObject.SetActive(true);
                car.localPosition = new Vector3(CustomerSpawnX[index], 0.52f, -3.4f);
                car.localRotation = Quaternion.identity;
            }
            SaveCustomer(index);
        }

        private void SaveCustomer(int index)
        {
            string key = SavePrefix + index + "_";
            PlayerPrefs.SetInt(key + "State", customerState[index]);
            PlayerPrefs.SetInt(key + "Package", customerPackage[index]);
            PlayerPrefs.SetInt(key + "Quote", customerQuote[index]);
            PlayerPrefs.SetInt(key + "SaleRecorded", customerSaleRecorded[index] ? 1 : 0);
            PlayerPrefs.SetInt(key + "ReceiptNumber", receiptNumber[index]);
            PlayerPrefs.SetInt(key + "ReceiptAmount", receiptAmount[index]);
            PlayerPrefs.SetInt(key + "ReceiptPackage", receiptPackage[index]);
            PlayerPrefs.SetInt(key + "Bay", Mathf.Clamp(fittingBayIndex[index], 0, 1));
            PlayerPrefs.SetFloat(key + "Duration", Mathf.Max(1f, serviceTotal[index]));
            long finish = customerState[index] == 2 ? DateTime.UtcNow.AddSeconds(Mathf.Max(0f, serviceRemaining[index])).Ticks : 0L;
            PlayerPrefs.SetString(key + "FinishUtc", finish.ToString());
            if (customerLabels[index] != null)
                customerLabels[index].text = Names[index].Replace("Customer - ", "") + "\n" + StateLabel(customerState[index]);
            PlayerPrefs.Save();
        }

        private void RestoreCustomer(int index)
        {
            string key = SavePrefix + index + "_";
            customerState[index] = Mathf.Clamp(PlayerPrefs.GetInt(key + "State", 0), 0, 9);
            fittingBayIndex[index] = Mathf.Clamp(PlayerPrefs.GetInt(key + "Bay", 0), 0, 1);
            if (customerState[index] >= 7 && customerState[index] <= 9) customerState[index] = 0;
            vehicleRouteStep[index] = 0;
            customerPackage[index] = Mathf.Clamp(PlayerPrefs.GetInt(key + "Package", customerPackage[index]), 0, PackageNames.Length - 1);
            customerQuote[index] = Mathf.Clamp(PlayerPrefs.GetInt(key + "Quote", customerQuote[index]), 5000, 1000000);
            customerSaleRecorded[index] = PlayerPrefs.GetInt(key + "SaleRecorded", 0) == 1;
            receiptNumber[index] = Mathf.Max(0, PlayerPrefs.GetInt(key + "ReceiptNumber", 0));
            receiptAmount[index] = Mathf.Clamp(PlayerPrefs.GetInt(key + "ReceiptAmount", 0), 0, 1000000);
            receiptPackage[index] = Mathf.Clamp(PlayerPrefs.GetInt(key + "ReceiptPackage", customerPackage[index]), 0, PackageNames.Length - 1);
            if (customerState[index] == 2)
            {
                long ticks = 0L;
                long.TryParse(PlayerPrefs.GetString(key + "FinishUtc", "0"), out ticks);
                if (ticks > DateTime.MinValue.Ticks && ticks <= DateTime.MaxValue.Ticks)
                {
                    serviceRemaining[index] = Mathf.Max(0f, (float)(new DateTime(ticks, DateTimeKind.Utc) - DateTime.UtcNow).TotalSeconds);
                    serviceTotal[index] = Mathf.Max(serviceRemaining[index], PlayerPrefs.GetFloat(key + "Duration", 18f + customerPackage[index] * 2f));
                    if (serviceRemaining[index] <= 0f) customerState[index] = 3;
                }
                else customerState[index] = 1;
            }
            if (customerState[index] >= 2 && customerState[index] != 5 && customerState[index] != 6)
            {
                ApplyCustomerDecoration(index);
                UpdateDecorationInstallProgress(index);
            }
            if (customerState[index] == 5 || customerState[index] == 6 || customerState[index] == 2 || customerState[index] == 3)
            {
                Transform movingCar = queueRoot != null ? queueRoot.Find(Cars[index]) : null;
                if (movingCar != null)
                {
                    if (customerState[index] == 6) movingCar.localPosition = new Vector3(6f, 0.52f, 23.4f);
                    else if (customerState[index] == 5) movingCar.localPosition = new Vector3(CustomerSpawnX[index], 0.52f, -3.4f);
                    else movingCar.localPosition = new Vector3(FittingBayX[Mathf.Clamp(fittingBayIndex[index], 0, 1)], 0.52f, 23.4f);
                }
            }
            if (customerLabels[index] != null)
                customerLabels[index].text = Names[index].Replace("Customer - ", "") + "\n" + StateLabel(customerState[index]);
            SaveCustomer(index);
        }

        private void UpdateCustomerCounterInteraction(int index)
        {
            Transform customer = customerBodies[index];
            if (customer == null || queueRoot == null) return;
            Vector3 target = customerState[index] == 7
                ? new Vector3(11.2f, 0.95f, 7.2f)
                : new Vector3(CustomerSpawnX[index], 0.95f, 0f);
            Vector3 delta = target - customer.localPosition;
            if (delta.sqrMagnitude > 0.035f)
            {
                Vector3 direction = delta.normalized;
                customer.localRotation = Quaternion.Slerp(customer.localRotation,
                    Quaternion.LookRotation(direction, Vector3.up), Time.deltaTime * 7f);
                customer.localPosition = Vector3.MoveTowards(customer.localPosition, target,
                    CustomerWalkSpeed * Time.deltaTime);
                float swing = Mathf.Sin(Time.time * 8f) * 24f;
                for (int leg = 0; leg < 2; leg++)
                    if (customerLegs[index, leg] != null)
                        customerLegs[index, leg].localRotation = Quaternion.Euler(leg == 0 ? swing : -swing, 0f, 0f);
                return;
            }
            for (int leg = 0; leg < 2; leg++)
                if (customerLegs[index, leg] != null) customerLegs[index, leg].localRotation = Quaternion.identity;
            if (customerState[index] == 7)
            {
                customerState[index] = 8;
                customerTalkRemaining[index] = 5.5f;
                FindMechanicForConversation(index, customer);
                SaveCustomer(index);
            }
            else if (customerState[index] == 9)
            {
                customerState[index] = 1;
                SaveCustomer(index);
            }
        }

        private void CreateCustomerFace(Transform head)
        {
            GameObject leftEye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            leftEye.name = "Customer Eye Left";
            leftEye.transform.SetParent(head, false);
            leftEye.transform.localPosition = new Vector3(-0.16f, 0.04f, 0.27f);
            leftEye.transform.localScale = new Vector3(0.075f, 0.055f, 0.035f);
            GameObject rightEye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rightEye.name = "Customer Eye Right";
            rightEye.transform.SetParent(head, false);
            rightEye.transform.localPosition = new Vector3(0.16f, 0.04f, 0.27f);
            rightEye.transform.localScale = new Vector3(0.075f, 0.055f, 0.035f);
            GameObject mouth = GameObject.CreatePrimitive(PrimitiveType.Cube);
            mouth.name = "Customer Mouth";
            mouth.transform.SetParent(head, false);
            mouth.transform.localPosition = new Vector3(0f, -0.15f, 0.285f);
            mouth.transform.localScale = new Vector3(0.16f, 0.025f, 0.025f);
            foreach (Transform feature in new Transform[] { leftEye.transform, rightEye.transform, mouth.transform })
            {
                Collider featureCollider = feature.GetComponent<Collider>();
                if (featureCollider != null) Destroy(featureCollider);
                Renderer featureRenderer = feature.GetComponent<Renderer>();
                if (featureRenderer != null) featureRenderer.material.color = new Color(0.08f, 0.07f, 0.06f);
            }
        }

        private void FindMechanicForConversation(int customerIndex, Transform customer)
        {
            MakkahAutoNpcBehaviour[] candidates = FindObjectsOfType<MakkahAutoNpcBehaviour>();
            float nearest = float.MaxValue;
            customerMechanics[customerIndex] = null;
            customerMechanicNames[customerIndex] = "Shop Team";
            for (int i = 0; i < candidates.Length; i++)
            {
                MakkahAutoNpcBehaviour candidate = candidates[i];
                if (candidate == null) continue;
                MakkahAutoNpcIdentity identity = candidate.GetComponent<MakkahAutoNpcIdentity>();
                if (identity == null || !identity.isOnDuty || (identity.role != "son" && identity.role != "owner" && identity.role != "worker")) continue;
                bool alreadyTalking = false;
                for (int other = 0; other < customerMechanics.Length; other++)
                    if (other != customerIndex && customerMechanics[other] == candidate) { alreadyTalking = true; break; }
                if (alreadyTalking) continue;
                float distance = Vector3.Distance(candidate.transform.position, customer.position);
                if (distance < nearest)
                {
                    nearest = distance;
                    customerMechanics[customerIndex] = candidate;
                    customerMechanicNames[customerIndex] = string.IsNullOrWhiteSpace(identity.displayName) ? "Shop Team" : identity.displayName;
                }
            }
            if (customerMechanics[customerIndex] != null)
                customerMechanics[customerIndex].SetCustomerConversationFocus(customer);
        }

        private string BuildConversationLine(int customerIndex, int line)
        {
            string customerName = Names[Mathf.Clamp(customerIndex, 0, Names.Length - 1)].Replace("Customer - ", "");
            string mechanicName = customerMechanicNames[customerIndex];
            string speaker = line == 1 || line == 3 ? mechanicName : customerName;
            return speaker + ": " + ConversationLines[Mathf.Clamp(line, 0, ConversationLines.Length - 1)];
        }

        private void UpdateCustomerConversationAnimation(int index)
        {
            conversationPhase += Time.deltaTime * 5f;
            float gesture = Mathf.Sin(conversationPhase) * 22f;
            for (int arm = 0; arm < 2; arm++)
                if (customerArms[index, arm] != null)
                    customerArms[index, arm].localRotation = customerArmRest[index, arm] *
                        Quaternion.Euler(arm == 0 ? -gesture : gesture, 0f, arm == 0 ? -18f : 18f);
            if (customerHeads[index] != null)
            {
                float nod = Mathf.Sin(conversationPhase * 0.7f) * 5f;
                customerHeads[index].localRotation = customerHeadRest[index] * Quaternion.Euler(nod, 0f, 0f);
            }
        }

        private void ResetCustomerConversationPose(int index)
        {
            for (int arm = 0; arm < 2; arm++)
                if (customerArms[index, arm] != null)
                    customerArms[index, arm].localRotation = customerArmRest[index, arm];
            if (customerHeads[index] != null) customerHeads[index].localRotation = customerHeadRest[index];
        }

        private int FindFreeFittingBay(int customerIndex)
        {
            int capacity = 2;
            MakkahAutoBusinessManager business = GetComponent<MakkahAutoBusinessManager>();
            if (business != null) capacity = Mathf.Clamp(business.ActiveFitterCount, 0, 2);
            if (capacity <= 0) return -1;
            bool[] occupied = new bool[2];
            for (int i = 0; i < customerState.Length; i++)
            {
                if (i == customerIndex || (customerState[i] != 2 && customerState[i] != 3 && customerState[i] != 5 && !(customerState[i] == 6 && vehicleRouteStep[i] < 1))) continue;
                int bay = Mathf.Clamp(fittingBayIndex[i], 0, 1);
                occupied[bay] = true;
            }
            for (int bay = 0; bay < capacity; bay++)
                if (!occupied[bay]) return bay;
            return -1;
        }

        private void UpdateCustomerVehicleRoute(int index)
        {
            if (queueRoot == null) return;
            Transform car = queueRoot.Find(Cars[index]);
            if (car == null) return;

            Vector3 target;
            if (customerState[index] == 5)
            {
                if (vehicleRouteStep[index] == 0) target = new Vector3(CustomerSpawnX[index], 0.52f, 3.5f);
                else if (vehicleRouteStep[index] == 1) target = new Vector3(FittingBayX[Mathf.Clamp(fittingBayIndex[index], 0, 1)], 0.52f, 3.5f);
                else target = new Vector3(FittingBayX[Mathf.Clamp(fittingBayIndex[index], 0, 1)], 0.52f, 23.4f);
            }
            else
            {
                if (vehicleRouteStep[index] == 0) target = new Vector3(6f, 0.52f, 3.5f);
                else if (vehicleRouteStep[index] == 1) target = new Vector3(CustomerSpawnX[index], 0.52f, 3.5f);
                else if (vehicleRouteStep[index] == 2) target = new Vector3(CustomerSpawnX[index], 0.52f, -3.4f);
                else target = new Vector3(CustomerSpawnX[index], 0.52f, -15.4f);
            }

            Vector3 delta = target - car.localPosition;
            UpdateCustomerCarLights(car, delta, index);
            if (delta.sqrMagnitude > 0.01f)
            {
                Vector3 direction = delta.normalized;
                Quaternion desired = Quaternion.LookRotation(direction, Vector3.up);
                car.localRotation = Quaternion.Slerp(car.localRotation, desired, Time.deltaTime * 4f);
                car.localPosition = Vector3.MoveTowards(car.localPosition, target, VehicleDriveSpeed * Time.deltaTime);
                return;
            }

            vehicleRouteStep[index]++;
            if (customerState[index] == 5 && vehicleRouteStep[index] >= 3)
            {
                customerState[index] = 2;
                MakkahAutoBusinessManager business = GetComponent<MakkahAutoBusinessManager>();
                float baseDuration = 18f + customerPackage[index] * 2f;
                serviceRemaining[index] = business != null ? business.GetFittingDuration(baseDuration) : baseDuration;
                serviceTotal[index] = Mathf.Max(1f, serviceRemaining[index]);
                ApplyCustomerDecoration(index);
                UpdateDecorationInstallProgress(index);
                UpdateFitterPositions();
                SaveCustomer(index);
            }
            else if (customerState[index] == 6 && vehicleRouteStep[index] >= 4)
            {
                if (!customerSaleRecorded[index])
                {
                    // Persist the per-order guard before applying ledger/reputation side effects.
                    // This makes a restored delivery route idempotent if the exit sequence resumes.
                    customerSaleRecorded[index] = true;
                    SaveCustomer(index);
                    MakkahAutoBusinessManager business = GetComponent<MakkahAutoBusinessManager>();
                    if (business != null)
                        business.RecordCustomerSale(customerPackage[index], customerQuote[index], business.CustomerReviewForPackage(customerPackage[index]));
                    shopRevenue = Mathf.Min(2000000000, shopRevenue + customerQuote[index]);
                    reputation = Mathf.Min(100, reputation + 1);
                    PlayerPrefs.SetInt("PSR_MakkahAuto_CustomerReputation", reputation);
                    PlayerPrefs.SetInt("PSR_MakkahAuto_CustomerRevenue", shopRevenue);
                    PlayerPrefs.SetInt("PSR_MakkahAuto_CustomerJobs", PlayerPrefs.GetInt("PSR_MakkahAuto_CustomerJobs", 0) + 1);
                    PlayerPrefs.Save();
                }
                if (receiptNumber[index] <= 0)
                {
                    int nextReceipt = Mathf.Max(0, PlayerPrefs.GetInt(ReceiptSequenceKey, 0)) + 1;
                    receiptNumber[index] = nextReceipt;
                    receiptAmount[index] = Mathf.Max(0, customerQuote[index]);
                    receiptPackage[index] = customerPackage[index];
                    PlayerPrefs.SetInt(ReceiptSequenceKey, nextReceipt);
                    string historyKey = ReceiptHistoryPrefix + (nextReceipt % ReceiptHistoryCapacity);
                    PlayerPrefs.SetInt(historyKey + "Number", nextReceipt);
                    PlayerPrefs.SetString(historyKey + "Customer", Names[index].Replace("Customer - ", ""));
                    PlayerPrefs.SetInt(historyKey + "Package", receiptPackage[index]);
                    PlayerPrefs.SetInt(historyKey + "Amount", receiptAmount[index]);
                    PlayerPrefs.SetString(historyKey + "Utc", DateTime.UtcNow.ToString("o"));
                    PlayerPrefs.Save();
                }
                customerState[index] = 4;
                SaveCustomer(index);
            }
        }

        private void CreateCustomerCarLights(Transform car)
        {
            AddCarLight(car, "Front Left Headlamp", new Vector3(-0.68f, 0.38f, 1.93f), new Vector3(0.34f, 0.12f, 0.045f), new Color(0.72f, 0.86f, 1f));
            AddCarLight(car, "Front Right Headlamp", new Vector3(0.68f, 0.38f, 1.93f), new Vector3(0.34f, 0.12f, 0.045f), new Color(0.72f, 0.86f, 1f));
            AddCarLight(car, "Rear Left Tail Lamp", new Vector3(-0.68f, 0.39f, -1.93f), new Vector3(0.34f, 0.15f, 0.05f), new Color(0.30f, 0.025f, 0.02f));
            AddCarLight(car, "Rear Right Tail Lamp", new Vector3(0.68f, 0.39f, -1.93f), new Vector3(0.34f, 0.15f, 0.05f), new Color(0.30f, 0.025f, 0.02f));
            AddCarLight(car, "Left Front Indicator", new Vector3(-0.88f, 0.39f, 1.90f), new Vector3(0.10f, 0.11f, 0.05f), new Color(0.35f, 0.15f, 0.01f));
            AddCarLight(car, "Right Front Indicator", new Vector3(0.88f, 0.39f, 1.90f), new Vector3(0.10f, 0.11f, 0.05f), new Color(0.35f, 0.15f, 0.01f));
            AddCarLight(car, "Left Rear Indicator", new Vector3(-0.88f, 0.39f, -1.90f), new Vector3(0.10f, 0.11f, 0.05f), new Color(0.35f, 0.15f, 0.01f));
            AddCarLight(car, "Right Rear Indicator", new Vector3(0.88f, 0.39f, -1.90f), new Vector3(0.10f, 0.11f, 0.05f), new Color(0.35f, 0.15f, 0.01f));
            AddCarLight(car, "Left Reverse Lamp", new Vector3(-0.42f, 0.39f, -1.94f), new Vector3(0.16f, 0.09f, 0.045f), new Color(0.42f, 0.42f, 0.42f));
            AddCarLight(car, "Right Reverse Lamp", new Vector3(0.42f, 0.39f, -1.94f), new Vector3(0.16f, 0.09f, 0.045f), new Color(0.42f, 0.42f, 0.42f));
        }

        private static void AddCarLight(Transform parent, string name, Vector3 position, Vector3 scale, Color color)
        {
            GameObject light = GameObject.CreatePrimitive(PrimitiveType.Cube);
            light.name = name;
            light.transform.SetParent(parent, false);
            light.transform.localPosition = position;
            light.transform.localScale = scale;
            Collider collider = light.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            Renderer renderer = light.GetComponent<Renderer>();
            if (renderer != null) renderer.material.color = color;
        }

        private void UpdateCustomerCarLights(Transform car, Vector3 delta, int index)
        {
            bool moving = delta.sqrMagnitude > 0.01f;
            float blink = Mathf.Repeat(Time.time, 0.8f) < 0.4f ? 1f : 0.12f;
            bool leftTurn = moving && delta.x < -0.12f;
            bool rightTurn = moving && delta.x > 0.12f;
            bool reversing = moving && Vector3.Dot(car.forward, delta.normalized) < -0.15f;
            bool braking = !moving || delta.magnitude < 0.85f;
            bool hazard = customerState[index] == 2;
            SetCarLamp(car, "Left Front Indicator", leftTurn || hazard ? blink : 0.12f, new Color(1f, 0.42f, 0.04f));
            SetCarLamp(car, "Left Rear Indicator", leftTurn || hazard ? blink : 0.12f, new Color(1f, 0.42f, 0.04f));
            SetCarLamp(car, "Right Front Indicator", rightTurn || hazard ? blink : 0.12f, new Color(1f, 0.42f, 0.04f));
            SetCarLamp(car, "Right Rear Indicator", rightTurn || hazard ? blink : 0.12f, new Color(1f, 0.42f, 0.04f));
            SetCarLamp(car, "Rear Left Tail Lamp", braking ? 1f : 0.35f, new Color(1f, 0.025f, 0.015f));
            SetCarLamp(car, "Rear Right Tail Lamp", braking ? 1f : 0.35f, new Color(1f, 0.025f, 0.015f));
            SetCarLamp(car, "Left Reverse Lamp", reversing ? 1f : 0.08f, Color.white);
            SetCarLamp(car, "Right Reverse Lamp", reversing ? 1f : 0.08f, Color.white);
        }

        private static void SetCarLamp(Transform car, string name, float intensity, Color color)
        {
            Transform lamp = car.Find(name);
            if (lamp == null) return;
            Renderer renderer = lamp.GetComponent<Renderer>();
            if (renderer != null) renderer.material.color = color * intensity;
        }

        private void UpdateFitterPositions()
        {
            if (fitters == null || fitters.Length < 2) fitters = FindObjectsOfType<MakkahAutoFitterAnimation>();
            if (fitters == null || fitters.Length < 2) return;
            if (!fitterPositionsCached)
            {
                for (int i = 0; i < 2; i++) fitterRestPositions[i] = fitters[i].transform.localPosition;
                fitterPositionsCached = true;
            }

            int firstJob = -1;
            int secondJob = -1;
            for (int i = 0; i < customerState.Length; i++)
            {
                if (customerState[i] != 2) continue;
                if (firstJob < 0) firstJob = i;
                else if (secondJob < 0) secondJob = i;
            }
            for (int i = 0; i < fitters.Length && i < 2; i++)
                if (fitters[i] != null && !fitters[i].IsOnDuty) fitters[i].transform.localPosition = fitterRestPositions[i];
            int firstFitter = -1;
            int secondFitter = -1;
            for (int i = 0; i < fitters.Length; i++)
            {
                if (fitters[i] == null || !fitters[i].IsOnDuty) continue;
                if (firstFitter < 0) firstFitter = i;
                else if (secondFitter < 0) secondFitter = i;
            }
            if (firstJob < 0 || firstFitter < 0)
            {
                RestoreFitterPositions();
                return;
            }

            int firstBay = Mathf.Clamp(fittingBayIndex[firstJob], 0, 1);
            float firstX = FittingBayX[firstBay];
            fitters[firstFitter].transform.localPosition = new Vector3(firstX - 1.7f, fitterRestPositions[firstFitter].y, 21.4f);
            Transform firstCar = queueRoot != null ? queueRoot.Find(Cars[firstJob]) : null;
            Transform firstWorkPoint = GetDecorationWorkTarget(firstJob);
            fitters[firstFitter].SetWorkTarget(firstWorkPoint != null ? firstWorkPoint : firstCar);
            fitters[firstFitter].SetWorkStage(GetDecorationWorkStage(firstJob));
            if (secondJob >= 0 && secondFitter >= 0)
            {
                int secondBay = Mathf.Clamp(fittingBayIndex[secondJob], 0, 1);
                fitters[secondFitter].transform.localPosition = new Vector3(FittingBayX[secondBay] - 1.7f, fitterRestPositions[secondFitter].y, 21.4f);
                Transform secondCar = queueRoot != null ? queueRoot.Find(Cars[secondJob]) : null;
                Transform secondWorkPoint = GetDecorationWorkTarget(secondJob);
                fitters[secondFitter].SetWorkTarget(secondWorkPoint != null ? secondWorkPoint : secondCar);
                fitters[secondFitter].SetWorkStage(GetDecorationWorkStage(secondJob));
            }
            else if (secondFitter >= 0)
            {
                fitters[secondFitter].transform.localPosition = new Vector3(firstX + 1.7f, fitterRestPositions[secondFitter].y, 21.4f);
                Transform sharedWorkPoint = GetDecorationWorkTarget(firstJob);
                fitters[secondFitter].SetWorkTarget(sharedWorkPoint != null ? sharedWorkPoint : firstCar);
                fitters[secondFitter].SetWorkStage(GetDecorationWorkStage(firstJob));
            }
            fittersAtVehicle = true;
        }

        private Transform GetDecorationWorkTarget(int jobIndex)
        {
            if (queueRoot == null || jobIndex < 0 || jobIndex >= customerState.Length) return null;
            Transform car = queueRoot.Find(Cars[jobIndex]);
            Transform package = car != null ? car.Find("Customer Decoration Package " + customerPackage[jobIndex]) : null;
            if (package == null || package.childCount == 0) return car;

            float duration = Mathf.Max(1f, serviceTotal[jobIndex]);
            float elapsed = Mathf.Clamp01(1f - serviceRemaining[jobIndex] / duration);
            int partIndex = Mathf.Clamp(Mathf.FloorToInt(elapsed * package.childCount), 0, package.childCount - 1);
            return package.GetChild(partIndex);
        }

        private int GetDecorationWorkStage(int jobIndex)
        {
            if (jobIndex < 0 || jobIndex >= serviceTotal.Length) return 0;
            float duration = Mathf.Max(1f, serviceTotal[jobIndex]);
            Transform target = GetDecorationWorkTarget(jobIndex);
            string partName = target != null ? target.name : string.Empty;
            if (partName.IndexOf("LED", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                partName.IndexOf("Spoiler", System.StringComparison.OrdinalIgnoreCase) >= 0) return 1;
            if (partName.IndexOf("Seat", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                partName.IndexOf("Ambient", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                partName.IndexOf("Panel", System.StringComparison.OrdinalIgnoreCase) >= 0) return 2;
            if (customerState[jobIndex] == 2 && serviceRemaining[jobIndex] <= 2f) return 3;
            return 0;
        }

        private void RestoreFitterPositions()
        {
            if (!fitterPositionsCached || !fittersAtVehicle || fitters == null) return;
            for (int i = 0; i < 2 && i < fitters.Length; i++)
                if (fitters[i] != null)
                {
                    fitters[i].SetWorkTarget(null);
                    fitters[i].transform.localPosition = fitterRestPositions[i];
                }
            fittersAtVehicle = false;
        }

        private void ApplyCustomerDecoration(int index)
        {
            if (queueRoot == null) return;
            Transform car = queueRoot.Find(Cars[index]);
            if (car == null) return;
            string itemName = "Customer Decoration Package " + customerPackage[index];
            if (car.Find(itemName) != null) return;
            GameObject item = new GameObject(itemName);
            item.transform.SetParent(car, false);
            Color led = new Color(0.12f, 0.82f, 1f);
            int package = customerPackage[index];
            if (package == 0 || package == 5)
            {
                AddCarPart(item.transform, "Front LED", new Vector3(0f, 0.43f, 1.94f), new Vector3(1.2f, 0.07f, 0.06f), led);
                AddCarPart(item.transform, "Rear LED", new Vector3(0f, 0.42f, -1.94f), new Vector3(1.2f, 0.07f, 0.06f), led);
            }
            if (package == 1 || package == 5)
                AddCarPart(item.transform, "Seat Cover Accent", new Vector3(0f, 0.9f, 0f), new Vector3(1.1f, 0.08f, 0.7f), new Color(0.65f, 0.12f, 0.16f));
            if (package == 2 || package == 5)
                AddCarPart(item.transform, "HD Panel", new Vector3(0f, 0.92f, 0.2f), new Vector3(0.48f, 0.22f, 0.035f), led);
            if (package == 3 || package == 5)
            {
                AddCarPart(item.transform, "Ambient Left", new Vector3(-0.78f, 0.48f, 0f), new Vector3(0.04f, 0.04f, 1.1f), led);
                AddCarPart(item.transform, "Ambient Right", new Vector3(0.78f, 0.48f, 0f), new Vector3(0.04f, 0.04f, 1.1f), led);
            }
            if (package == 4 || package == 5)
                AddCarPart(item.transform, "Sport Spoiler", new Vector3(0f, 0.95f, -1.55f), new Vector3(1.35f, 0.09f, 0.28f), new Color(0.08f, 0.09f, 0.1f));

            for (int part = 0; part < item.transform.childCount; part++)
                item.transform.GetChild(part).gameObject.SetActive(false);
        }

        private void UpdateDecorationInstallProgress(int index)
        {
            if (queueRoot == null || index < 0 || index >= customerState.Length) return;
            Transform car = queueRoot.Find(Cars[index]);
            Transform package = car != null ? car.Find("Customer Decoration Package " + customerPackage[index]) : null;
            if (package == null) return;
            int total = package.childCount;
            if (total == 0) return;
            float duration = Mathf.Max(1f, serviceTotal[index]);
            float elapsed = Mathf.Clamp01(1f - serviceRemaining[index] / duration);
            int visibleCount = Mathf.Clamp(Mathf.CeilToInt(elapsed * total), 0, total);
            for (int part = 0; part < total; part++)
            {
                Transform component = package.GetChild(part);
                bool installed = part < visibleCount || customerState[index] == 3 || customerState[index] == 4 || customerState[index] == 6;
                if (component.gameObject.activeSelf != installed) component.gameObject.SetActive(installed);
            }
        }

        private int GetInstalledDecorationPartCount(int index)
        {
            Transform car = queueRoot != null ? queueRoot.Find(Cars[index]) : null;
            Transform package = car != null ? car.Find("Customer Decoration Package " + customerPackage[index]) : null;
            if (package == null) return 0;
            int installed = 0;
            for (int i = 0; i < package.childCount; i++)
                if (package.GetChild(i).gameObject.activeSelf) installed++;
            return installed;
        }

        private int GetDecorationPartCount(int index)
        {
            Transform car = queueRoot != null ? queueRoot.Find(Cars[index]) : null;
            Transform package = car != null ? car.Find("Customer Decoration Package " + customerPackage[index]) : null;
            return package != null ? package.childCount : 0;
        }

        private static string StateLabel(int state)
        {
            switch (state)
            {
                case 0: return "WAITING";
                case 1: return "NEGOTIATING";
                case 2: return "FITTING";
                case 3: return "READY FOR DELIVERY";
                case 4: return "DELIVERED";
                case 5: return "DRIVING INTO WORKSHOP";
                case 6: return "EXITING TO RAILWAY ROAD";
                case 7: return "WALKING TO COUNTER";
                case 8: return "TALKING TO MECHANIC";
                case 9: return "RETURNING TO CAR";
                default: return "UNKNOWN";
            }
        }

        private static Transform FindPlayer()
        {
            PlayerOnFootController foot = FindObjectOfType<PlayerOnFootController>();
            if (foot != null) return foot.transform;
            PlayerVehicleExitController exit = FindObjectOfType<PlayerVehicleExitController>();
            if (exit != null) return exit.transform;
            ArcadeVehicleController vehicle = FindObjectOfType<ArcadeVehicleController>();
            return vehicle != null ? vehicle.transform : null;
        }

        private void CreateCustomer(int index, float x)
        {
            GameObject person = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            person.name = Names[index] + " - Waiting";
            person.transform.SetParent(queueRoot, false);
            person.transform.localPosition = new Vector3(x, 0.95f, 0f);
            customerBodies[index] = person.transform;
            person.transform.localScale = new Vector3(0.62f, 0.95f, 0.62f);
            Collider collider = person.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            Renderer body = person.GetComponent<Renderer>();
            if (body != null) body.material.color = index == 0 ? new Color(0.18f, 0.38f, 0.58f) :
                index == 1 ? new Color(0.42f, 0.28f, 0.16f) : new Color(0.18f, 0.42f, 0.28f);

            GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Customer Head";
            customerHeads[index] = head.transform;
            head.transform.SetParent(person.transform, false);
            head.transform.localPosition = new Vector3(0f, 0.78f, 0f);
            head.transform.localScale = new Vector3(0.62f, 0.62f, 0.62f);
            Collider headCollider = head.GetComponent<Collider>();
            if (headCollider != null) Destroy(headCollider);
            Renderer face = head.GetComponent<Renderer>();
            if (face != null) face.material.color = new Color(0.62f, 0.43f, 0.31f);
            CreateCustomerFace(head.transform);

            GameObject label = new GameObject("Customer Queue Nameplate");
            label.transform.SetParent(person.transform, false);
            label.transform.localPosition = new Vector3(0f, 1.15f, 0f);
            TextMesh text = label.AddComponent<TextMesh>();
            text.text = Names[index].Replace("Customer - ", "") + "\nWAITING";
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 40;
            text.characterSize = 0.065f;
            text.color = Color.white;
            text.fontStyle = FontStyle.Bold;
            customerLabels[index] = text;
            for (int leg = 0; leg < 2; leg++)
            {
                GameObject limb = GameObject.CreatePrimitive(PrimitiveType.Cube);
                limb.name = "Customer Walking Leg " + leg;
                limb.transform.SetParent(person.transform, false);
                limb.transform.localPosition = new Vector3(leg == 0 ? -0.18f : 0.18f, -0.42f, 0f);
                limb.transform.localScale = new Vector3(0.16f, 0.52f, 0.18f);
                Collider limbCollider = limb.GetComponent<Collider>();
                if (limbCollider != null) Destroy(limbCollider);
                Renderer limbRenderer = limb.GetComponent<Renderer>();
                if (limbRenderer != null) limbRenderer.material.color = new Color(0.10f, 0.12f, 0.15f);
                customerLegs[index, leg] = limb.transform;
            }
            for (int arm = 0; arm < 2; arm++)
            {
                GameObject limb = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                limb.name = "Customer Conversation Arm " + arm;
                limb.transform.SetParent(person.transform, false);
                limb.transform.localPosition = new Vector3(arm == 0 ? -0.34f : 0.34f, 0.18f, 0.04f);
                limb.transform.localRotation = Quaternion.Euler(0f, 0f, arm == 0 ? -10f : 10f);
                limb.transform.localScale = new Vector3(0.16f, 0.42f, 0.16f);
                Collider armCollider = limb.GetComponent<Collider>();
                if (armCollider != null) Destroy(armCollider);
                Renderer armRenderer = limb.GetComponent<Renderer>();
                if (armRenderer != null) armRenderer.material.color = body != null ? body.material.color : Color.gray;
                customerArms[index, arm] = limb.transform;
                customerArmRest[index, arm] = limb.transform.localRotation;
            }
            if (customerHeads[index] != null) customerHeadRest[index] = customerHeads[index].localRotation;
            label.AddComponent<MakkahAutoNpcNameplate>();
        }

        private void CreateCustomerCar(int index, float x, float z)
        {
            GameObject car = new GameObject(Cars[index]);
            car.transform.SetParent(queueRoot, false);
            car.transform.localPosition = new Vector3(x, 0.52f, z);
            car.transform.localScale = Vector3.one;
            AddCarPart(car.transform, "Body", new Vector3(0f, 0.1f, 0f),
                index == 2 ? new Vector3(2.25f, 0.75f, 4.1f) : new Vector3(2.0f, 0.62f, 3.8f), Paint[index]);
            AddCarPart(car.transform, "Cabin", new Vector3(0f, 0.68f, -0.12f),
                index == 1 ? new Vector3(1.55f, 0.65f, 1.75f) : new Vector3(1.55f, 0.72f, 1.9f),
                new Color(0.10f, 0.14f, 0.18f));
            CreateCustomerCarLights(car.transform);
            for (int side = -1; side <= 1; side += 2)
            for (int axle = -1; axle <= 1; axle += 2)
            {
                GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                wheel.name = "Customer Car Wheel";
                wheel.transform.SetParent(car.transform, false);
                wheel.transform.localPosition = new Vector3(side * 1.02f, -0.20f, axle * 1.22f);
                wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                wheel.transform.localScale = new Vector3(0.32f, 0.16f, 0.32f);
                Collider wheelCollider = wheel.GetComponent<Collider>();
                if (wheelCollider != null) Destroy(wheelCollider);
                Renderer wheelRenderer = wheel.GetComponent<Renderer>();
                if (wheelRenderer != null) wheelRenderer.material.color = new Color(0.045f, 0.05f, 0.055f);
            }
        }

        private void CreateQueueMarker(int index, float x, float z)
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            marker.name = "Customer Queue Parking Bay " + (index + 1);
            marker.transform.SetParent(queueRoot, false);
            marker.transform.localPosition = new Vector3(x, 0.025f, z - 3.4f);
            marker.transform.localScale = new Vector3(4.0f, 0.05f, 7.0f);
            Collider markerCollider = marker.GetComponent<Collider>();
            if (markerCollider != null) Destroy(markerCollider);
            Renderer renderer = marker.GetComponent<Renderer>();
            if (renderer != null) renderer.material.color = new Color(0.85f, 0.55f, 0.08f);
        }

        private static void AddCarPart(Transform parent, string name, Vector3 position, Vector3 scale, Color color)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            Renderer renderer = part.GetComponent<Renderer>();
            if (renderer != null) renderer.material.color = color;
        }
    }
}
