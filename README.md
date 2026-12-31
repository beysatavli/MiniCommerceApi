🛒 MiniCommerce API

ASP.NET Core Web API, Entity Framework Core ve PostgreSQL kullanılarak geliştirilmiş; rol bazlı yetkilendirme (Admin / Customer), veritabanı Transaction korumalı sipariş yönetimi, stok takibi ve indirim kuponu motoruna sahip e-ticaret backend servisidir.

🚀 Kullanılan Teknolojiler ve Mimari

• ASP.NET Core Web API: RESTful mimari ve rol bazlı erişim kontrolü ([Authorize(Roles = "Admin")])
• PostgreSQL & Entity Framework Core: Code-First yaklaşımı, ilişkisel tablolar (User, Product, Order, OrderItem, Coupon) ve Migration yönetimi
• Database Transactions (BeginTransactionAsync): Çoklu ürün siparişlerinde stok kontrolü ve hata anında otomatik geri alma (Rollback) garantisi
• JWT Authentication & SHA256: Rol bilgisi (ClaimTypes.Role) gömülü güvenli kimlik doğrulama
• Service Layer & Dependency Injection: IOrderService & OrderManager ile iş mantığı izolasyonu
• Global Exception Handling: ExceptionMiddleware ile merkezi hata yakalama ve standart JSON hata yanıtları
• Swagger / OpenAPI: JWT Bearer destekli canlı test dokümantasyonu

📂 Proje Klasör Yapısı

Kodu Göster
Diyagram SVG'sini indir

🔗 API Uç Noktaları (Endpoints)


Kimlik Doğrulama (/api/Auth)


Metot	Uç Nokta	Açıklama
POST
	/api/Auth/register	Yeni Admin veya Customer hesabı oluşturur
POST
	/api/Auth/login	Giriş yapar ve rol bilgisi içeren JWT Token üretir

Kimlik Doğrulama (/api/Auth)E-Tablolar'a aktar

Ürünler (/api/Products)


Metot	Uç Nokta	Yetki	Açıklama
GET
	/api/Products	Herkes	Tüm ürünleri listeler
GET
	/api/Products/search	Herkes	Kelime, fiyat aralığı ve stok durumuna göre filtreleme yapar
POST
	/api/Products	🔒 Admin	Yeni ürün ekler
PATCH
	/api/Products/{id}/stock	🔒 Admin	Ürün stoğunu günceller

Ürünler (/api/Products)E-Tablolar'a aktar

Siparişler (/api/Orders)


Metot	Uç Nokta	Yetki	Açıklama
POST
	/api/Orders	🔒 Giriş Yapmış	Stok kontrolü ve kupon indirimiyle Transaction korumalı sipariş oluşturur
GET
	/api/Orders/my-orders	🔒 Giriş Yapmış	Kullanıcının kendi sipariş geçmişini detaylarıyla listeler
GET
	/api/Orders/all	🔒 Admin	Sistemdeki tüm müşteri siparişlerini listeler
PATCH
	/api/Orders/{id}/status	🔒 Admin	Sipariş durumunu (Approved, Shipped, Cancelled) günceller

Siparişler (/api/Orders)E-Tablolar'a aktar

İndirim Kuponları (/api/Coupons)


Metot	Uç Nokta	Yetki	Açıklama
POST
	/api/Coupons	🔒 Admin	Yüzdelik indirim kuponu tanımlar
GET
	/api/Coupons/validate/{code}	🔒 Giriş Yapmış	Kupon kodunun geçerliliğini ve süresini kontrol eder

İndirim Kuponları (/api/Coupons)E-Tablolar'a aktar

⚙️ Kurulum ve Çalıştırma

1. Projeyi klonlayın:bash
git clone https://github.com/beysatavli/MiniCommerceApi.git
cd MiniCommerceApi
Kodu dikkatli kullanın.
2. Veritabanı bağlantısını yapılandırın:
appsettings.json dosyasındaki DefaultConnection alanını kendi PostgreSQL ayarlarınıza göre güncelleyin.
3. Veritabanı tablolarını oluşturun ve uygulamayı başlatın:bash
dotnet ef database update
dotnet run
Kodu dikkatli kullanın.
Tarayıcınızda http://localhost:XXXX/swagger adresine giderek uç noktaları test edebilirsiniz.
