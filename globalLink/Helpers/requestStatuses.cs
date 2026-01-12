namespace globalLink.Helpers
{
    public static class RequestStatuses
    {
        public const string Draft = "Draft";              // لسه العميل كاتب الطلب لكن مش منشور
        public const string Open = "Open";                // منشور وبانتظار عروض من الترافلرز
        public const string InNegotiation = "InNegotiation"; // في مرحلة العروض والمفاوضات
        public const string Assigned = "Assigned";        // تم اختيار ترافلر وبدأ التنفيذ
        public const string InTransit = "InTransit";      // الترافلر حالياً شايل الطلب في الرحلة
        public const string Delivered = "Delivered";      // تم التسليم للعميل
        public const string Cancelled = "Cancelled";      // العميل أو الترافلر ألغى الطلب
        public const string Disputed = "Disputed";        // حالة نزاع (مثلاً لو العميل معترض)
    }
}