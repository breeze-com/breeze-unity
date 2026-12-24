using System;
using System.Collections.Generic;
using NUnit.Framework;
using Newtonsoft.Json;

namespace BreezeSdk.Runtime.Tests
{
    /// <summary>
    /// Expanded tests for BreezeNativeModels — covers payment verification types,
    /// edge cases, and additional serialization scenarios.
    /// Does NOT duplicate tests from TestBreezeNativeModels.cs.
    /// </summary>
    public class TestBreezeNativeModelsExpanded
    {
        // ─── BrzPaymentDialogDismissReason ──────────────────────────────────

        [Test]
        public void DismissReason_GoogleStoreTapped_HasValue3()
        {
            Assert.AreEqual(3, (int)BrzPaymentDialogDismissReason.GoogleStoreTapped);
        }

        [Test]
        public void DismissReason_CloseTapped_SerializesToString()
        {
            Assert.AreEqual("\"CloseTapped\"", JsonConvert.SerializeObject(BrzPaymentDialogDismissReason.CloseTapped));
        }

        [Test]
        public void DismissReason_DirectPaymentTapped_SerializesToString()
        {
            Assert.AreEqual("\"DirectPaymentTapped\"", JsonConvert.SerializeObject(BrzPaymentDialogDismissReason.DirectPaymentTapped));
        }

        [Test]
        public void DismissReason_AppStoreTapped_SerializesToString()
        {
            Assert.AreEqual("\"AppStoreTapped\"", JsonConvert.SerializeObject(BrzPaymentDialogDismissReason.AppStoreTapped));
        }

        [Test]
        public void DismissReason_GoogleStoreTapped_SerializesToString()
        {
            Assert.AreEqual("\"GoogleStoreTapped\"", JsonConvert.SerializeObject(BrzPaymentDialogDismissReason.GoogleStoreTapped));
        }

        [Test]
        public void DismissReason_DeserializesFromString_CloseTapped()
        {
            Assert.AreEqual(BrzPaymentDialogDismissReason.CloseTapped,
                JsonConvert.DeserializeObject<BrzPaymentDialogDismissReason>("\"CloseTapped\""));
        }

        [Test]
        public void DismissReason_DeserializesFromString_DirectPaymentTapped()
        {
            Assert.AreEqual(BrzPaymentDialogDismissReason.DirectPaymentTapped,
                JsonConvert.DeserializeObject<BrzPaymentDialogDismissReason>("\"DirectPaymentTapped\""));
        }

        [Test]
        public void DismissReason_DeserializesFromInt()
        {
            Assert.AreEqual(BrzPaymentDialogDismissReason.AppStoreTapped,
                JsonConvert.DeserializeObject<BrzPaymentDialogDismissReason>("2"));
        }

        [Test]
        public void DismissReason_AllValues_Count()
        {
            var values = Enum.GetValues(typeof(BrzPaymentDialogDismissReason));
            Assert.AreEqual(4, values.Length);
        }

        // ─── BrzPaymentOptionsTheme ─────────────────────────────────────────

        [Test]
        public void Theme_Auto_SerializesToString()
        {
            Assert.AreEqual("\"auto\"", JsonConvert.SerializeObject(BrzPaymentOptionsTheme.Auto));
        }

        [Test]
        public void Theme_DeserializesFromString_Auto()
        {
            Assert.AreEqual(BrzPaymentOptionsTheme.Auto,
                JsonConvert.DeserializeObject<BrzPaymentOptionsTheme>("\"auto\""));
        }

        [Test]
        public void Theme_AllValues_Count()
        {
            var values = Enum.GetValues(typeof(BrzPaymentOptionsTheme));
            Assert.AreEqual(3, values.Length);
        }

        [Test]
        public void Theme_IntValues()
        {
            Assert.AreEqual(0, (int)BrzPaymentOptionsTheme.Auto);
            Assert.AreEqual(1, (int)BrzPaymentOptionsTheme.Light);
            Assert.AreEqual(2, (int)BrzPaymentOptionsTheme.Dark);
        }

        // ─── BrzShowPaymentOptionsDialogRequest edge cases ──────────────────

        [Test]
        public void Request_AllFieldsNull_Serializes()
        {
            var request = new BrzShowPaymentOptionsDialogRequest();
            string json = JsonConvert.SerializeObject(request);
            Assert.IsNotNull(json);
            var rt = JsonConvert.DeserializeObject<BrzShowPaymentOptionsDialogRequest>(json);
            Assert.IsNull(rt.Title);
            Assert.IsNull(rt.ProductDisplayInfo);
            Assert.IsNull(rt.DirectPaymentUrl);
            Assert.IsNull(rt.Data);
            Assert.IsNull(rt.Theme);
        }

        [Test]
        public void Request_ThemeAuto_IncludedInJson()
        {
            var request = new BrzShowPaymentOptionsDialogRequest { Theme = BrzPaymentOptionsTheme.Auto };
            string json = JsonConvert.SerializeObject(request);
            Assert.IsTrue(json.Contains("\"theme\":\"auto\""));
        }

        [Test]
        public void Request_WithUnicodeTitle_Serializes()
        {
            var request = new BrzShowPaymentOptionsDialogRequest { Title = "支払いオプション 🎮" };
            string json = JsonConvert.SerializeObject(request);
            var rt = JsonConvert.DeserializeObject<BrzShowPaymentOptionsDialogRequest>(json);
            Assert.AreEqual("支払いオプション 🎮", rt.Title);
        }

        [Test]
        public void Request_WithEmptyData_Serializes()
        {
            var request = new BrzShowPaymentOptionsDialogRequest { Data = "" };
            string json = JsonConvert.SerializeObject(request);
            var rt = JsonConvert.DeserializeObject<BrzShowPaymentOptionsDialogRequest>(json);
            Assert.AreEqual("", rt.Data);
        }

        [Test]
        public void Request_DeserializesExtraFieldsIgnored()
        {
            string json = "{\"title\":\"T\",\"unknownField\":42,\"nested\":{\"deep\":true}}";
            var request = JsonConvert.DeserializeObject<BrzShowPaymentOptionsDialogRequest>(json);
            Assert.AreEqual("T", request.Title);
        }

        [Test]
        public void Request_DeserializesWrongTypeForTheme_Throws()
        {
            // Integer instead of string for theme — should still work due to enum converter
            string json = "{\"theme\":0}";
            var request = JsonConvert.DeserializeObject<BrzShowPaymentOptionsDialogRequest>(json);
            Assert.AreEqual(BrzPaymentOptionsTheme.Auto, request.Theme);
        }

        [Test]
        public void Request_JsonPropertyNames_AreCorrect()
        {
            var request = new BrzShowPaymentOptionsDialogRequest
            {
                Title = "T",
                ProductDisplayInfo = new BrzProductDisplayInfo { DisplayName = "P" },
                DirectPaymentUrl = "https://pay.breeze.cash/test",
                Data = "d",
                Theme = BrzPaymentOptionsTheme.Light
            };
            string json = JsonConvert.SerializeObject(request);
            Assert.IsTrue(json.Contains("\"title\""));
            Assert.IsTrue(json.Contains("\"product\""));
            Assert.IsTrue(json.Contains("\"directPaymentUrl\""));
            Assert.IsTrue(json.Contains("\"data\""));
            Assert.IsTrue(json.Contains("\"theme\""));
        }

        // Android's org.json optString reads an explicit JSON null as the string "null",
        // so unset optional fields must be left out of the request.
        [Test]
        public void Request_UnsetOptionalFields_AreOmittedFromJson()
        {
            var request = new BrzShowPaymentOptionsDialogRequest
            {
                ProductDisplayInfo = new BrzProductDisplayInfo
                {
                    DisplayName = "P",
                    OriginalPrice = "$2",
                    BreezePrice = "$1"
                }
            };
            string json = JsonConvert.SerializeObject(request);
            Assert.AreEqual("{\"product\":{\"displayName\":\"P\",\"originalPrice\":\"$2\",\"breezePrice\":\"$1\"}}", json);
        }

        [Test]
        public void WebviewRequest_UnsetOptionalFields_AreOmittedFromJson()
        {
            Assert.AreEqual("{}", JsonConvert.SerializeObject(new BrzShowPaymentWebviewRequest()));
        }

        // ─── BrzProductDisplayInfo edge cases ───────────────────────────────

        [Test]
        public void Product_UnicodeEmoji_Serializes()
        {
            var product = new BrzProductDisplayInfo
            {
                DisplayName = "💎 Gem Pack 💎",
                OriginalPrice = "¥1,000",
                BreezePrice = "¥800",
                Decoration = "🔥 20% off 🔥"
            };
            string json = JsonConvert.SerializeObject(product);
            var rt = JsonConvert.DeserializeObject<BrzProductDisplayInfo>(json);
            Assert.AreEqual("💎 Gem Pack 💎", rt.DisplayName);
            Assert.AreEqual("🔥 20% off 🔥", rt.Decoration);
        }

        [Test]
        public void Product_VeryLongDisplayName()
        {
            string longName = new string('X', 10000);
            var product = new BrzProductDisplayInfo { DisplayName = longName };
            string json = JsonConvert.SerializeObject(product);
            var rt = JsonConvert.DeserializeObject<BrzProductDisplayInfo>(json);
            Assert.AreEqual(10000, rt.DisplayName.Length);
        }

        [Test]
        public void Product_EmptyStrings()
        {
            var product = new BrzProductDisplayInfo
            {
                DisplayName = "",
                OriginalPrice = "",
                BreezePrice = "",
                Decoration = "",
                ProductIconUrl = ""
            };
            string json = JsonConvert.SerializeObject(product);
            var rt = JsonConvert.DeserializeObject<BrzProductDisplayInfo>(json);
            Assert.AreEqual("", rt.DisplayName);
            Assert.AreEqual("", rt.ProductIconUrl);
        }

        [Test]
        public void Product_SpecialCharsInStrings()
        {
            var product = new BrzProductDisplayInfo
            {
                DisplayName = "Test \"Product\" with <html> & 'quotes'",
            };
            string json = JsonConvert.SerializeObject(product);
            var rt = JsonConvert.DeserializeObject<BrzProductDisplayInfo>(json);
            Assert.AreEqual("Test \"Product\" with <html> & 'quotes'", rt.DisplayName);
        }

        [Test]
        public void Product_JsonPropertyNames_AreCorrect()
        {
            var product = new BrzProductDisplayInfo
            {
                DisplayName = "Coins",
                OriginalPrice = "$9.99",
                BreezePrice = "$7.99",
                Decoration = "20% off",
                ProductIconUrl = "https://cdn.example.com/icon.png"
            };
            string json = JsonConvert.SerializeObject(product);
            Assert.IsTrue(json.Contains("\"displayName\""));
            Assert.IsTrue(json.Contains("\"originalPrice\""));
            Assert.IsTrue(json.Contains("\"breezePrice\""));
            Assert.IsTrue(json.Contains("\"decoration\""));
            Assert.IsTrue(json.Contains("\"productIconUrl\""));
        }

        // ─── BrzShowPaymentOptionsResultCode ────────────────────────────────

        [Test]
        public void ResultCode_AllValues_Count()
        {
            var values = Enum.GetValues(typeof(BrzShowPaymentOptionsResultCode));
            Assert.AreEqual(4, values.Length);
        }

        // ─── BreezeEnvironment ──────────────────────────────────────────────

        [Test]
        public void BreezeEnvironment_Production_IsZero()
        {
            Assert.AreEqual(0, (int)BreezeEnvironment.Production);
        }

        [Test]
        public void BreezeEnvironment_Development_IsOne()
        {
            Assert.AreEqual(1, (int)BreezeEnvironment.Development);
        }

        [Test]
        public void BreezeEnvironment_AllValues_Count()
        {
            Assert.AreEqual(2, Enum.GetValues(typeof(BreezeEnvironment)).Length);
        }

        // ─── BrzShowPaymentWebviewRequest ───────────────────────────────────

        [Test]
        public void WebviewRequest_SerializesAndDeserializes()
        {
            var request = new BrzShowPaymentWebviewRequest
            {
                DirectPaymentUrl = "https://pay.breeze.cash/page_abc123",
                Data = "{\"orderId\":\"order-42\"}"
            };
            string json = JsonConvert.SerializeObject(request);
            var rt = JsonConvert.DeserializeObject<BrzShowPaymentWebviewRequest>(json);
            Assert.AreEqual("https://pay.breeze.cash/page_abc123", rt.DirectPaymentUrl);
            Assert.AreEqual("{\"orderId\":\"order-42\"}", rt.Data);
        }

        [Test]
        public void WebviewRequest_AllFieldsNull_Serializes()
        {
            var request = new BrzShowPaymentWebviewRequest();
            string json = JsonConvert.SerializeObject(request);
            var rt = JsonConvert.DeserializeObject<BrzShowPaymentWebviewRequest>(json);
            Assert.IsNull(rt.DirectPaymentUrl);
            Assert.IsNull(rt.Data);
        }

        [Test]
        public void WebviewRequest_JsonPropertyNames_Correct()
        {
            var request = new BrzShowPaymentWebviewRequest
            {
                DirectPaymentUrl = "https://pay.breeze.cash/test",
                Data = "payload"
            };
            string json = JsonConvert.SerializeObject(request);
            Assert.IsTrue(json.Contains("\"directPaymentUrl\""));
            Assert.IsTrue(json.Contains("\"data\""));
        }

        // ─── BrzShowPaymentWebviewResultCode ────────────────────────────────

        [Test]
        public void WebviewResultCode_HasExpectedValues()
        {
            Assert.AreEqual(0, (int)BrzShowPaymentWebviewResultCode.Success);
            Assert.AreEqual(1, (int)BrzShowPaymentWebviewResultCode.NullInput);
            Assert.AreEqual(2, (int)BrzShowPaymentWebviewResultCode.InvalidUtf8);
            Assert.AreEqual(3, (int)BrzShowPaymentWebviewResultCode.JsonDecodingFailed);
            Assert.AreEqual(4, (int)BrzShowPaymentWebviewResultCode.InvalidUrl);
        }

        [Test]
        public void WebviewResultCode_AllValues_Count()
        {
            Assert.AreEqual(5, Enum.GetValues(typeof(BrzShowPaymentWebviewResultCode)).Length);
        }

        // ─── DialogDismissedPayload: serialization ───────────────────────────

        [Test]
        public void DialogPayload_Serializes_CloseTapped()
        {
            var payload = new DialogDismissedPayload
            {
                Reason = BrzPaymentDialogDismissReason.CloseTapped,
                Data = "test"
            };
            string json = JsonConvert.SerializeObject(payload);
            Assert.IsTrue(json.Contains("\"CloseTapped\""));
            Assert.IsTrue(json.Contains("test"));
        }

        [Test]
        public void DialogPayload_Serializes_DirectPaymentTapped()
        {
            var payload = new DialogDismissedPayload { Reason = BrzPaymentDialogDismissReason.DirectPaymentTapped };
            string json = JsonConvert.SerializeObject(payload);
            Assert.IsTrue(json.Contains("\"DirectPaymentTapped\""));
        }

        [Test]
        public void DialogPayload_Serializes_AppStoreTapped()
        {
            var payload = new DialogDismissedPayload { Reason = BrzPaymentDialogDismissReason.AppStoreTapped };
            string json = JsonConvert.SerializeObject(payload);
            Assert.IsTrue(json.Contains("\"AppStoreTapped\""));
        }

        [Test]
        public void DialogPayload_Serializes_GoogleStoreTapped()
        {
            var payload = new DialogDismissedPayload { Reason = BrzPaymentDialogDismissReason.GoogleStoreTapped };
            string json = JsonConvert.SerializeObject(payload);
            Assert.IsTrue(json.Contains("\"GoogleStoreTapped\""));
        }

        [Test]
        public void DialogPayload_JsonPropertyNames_Correct()
        {
            var payload = new DialogDismissedPayload
            {
                Reason = BrzPaymentDialogDismissReason.CloseTapped,
                Data = "d"
            };
            string json = JsonConvert.SerializeObject(payload);
            Assert.IsTrue(json.Contains("\"reason\""));
            Assert.IsTrue(json.Contains("\"data\""));
        }

        [Test]
        public void DialogPayload_Roundtrip_PreservesAllFields()
        {
            var payload = new DialogDismissedPayload
            {
                Reason = BrzPaymentDialogDismissReason.DirectPaymentTapped,
                Data = "{\"url\":\"https://pay.breeze.cash/abc\"}"
            };
            string json = JsonConvert.SerializeObject(payload);
            var rt = JsonConvert.DeserializeObject<DialogDismissedPayload>(json);
            Assert.AreEqual(BrzPaymentDialogDismissReason.DirectPaymentTapped, rt.Reason);
            Assert.AreEqual("{\"url\":\"https://pay.breeze.cash/abc\"}", rt.Data);
        }

        [Test]
        public void DialogPayload_Roundtrip_NullData()
        {
            var payload = new DialogDismissedPayload
            {
                Reason = BrzPaymentDialogDismissReason.CloseTapped,
                Data = null
            };
            string json = JsonConvert.SerializeObject(payload);
            var rt = JsonConvert.DeserializeObject<DialogDismissedPayload>(json);
            Assert.AreEqual(BrzPaymentDialogDismissReason.CloseTapped, rt.Reason);
            Assert.IsNull(rt.Data);
        }

        [Test]
        public void DialogPayload_Roundtrip_EmptyData()
        {
            var payload = new DialogDismissedPayload
            {
                Reason = BrzPaymentDialogDismissReason.AppStoreTapped,
                Data = ""
            };
            string json = JsonConvert.SerializeObject(payload);
            var rt = JsonConvert.DeserializeObject<DialogDismissedPayload>(json);
            Assert.AreEqual(BrzPaymentDialogDismissReason.AppStoreTapped, rt.Reason);
            Assert.AreEqual("", rt.Data);
        }
    }
}