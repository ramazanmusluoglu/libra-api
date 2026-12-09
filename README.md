# Libra

Libra, kitap kataloğu, üyelik ve ödünç işlemlerini kapsayan bir .NET 10 Web API projesi. 

Projeyi bir API’de iş kurallarını nasıl ele aldığımı ve kodu katmanlara nasıl ayırdığımı göstermek amacıyla geliştirdim.

- Kitap, yazar ve kategori kayıtları yönetilebiliyor.
- Listeleme uçlarında arama, sıralama ve sayfalama var.
- Üyelik akışı e-posta doğrulama, JWT ile giriş, oturum yenileme ve parola sıfırlamayı kapsıyor.
- Kitap ödünç verme işlemi mevcut.

## Proje yapısı

Projeyi Clean Architecture yaklaşımıyla dört katmana ayırdım. Kayıtları değiştiren işlemler için command, okuma işlemleri için query kullanılıyor. Her iki işlem grubu da aynı SQL Server veritabanına bağlanıyor.

- [`Libra.Api`](Libra.Api/) HTTP isteklerini karşılar. Controller’lar, request ve response modelleri, yetkilendirme ve hata yanıtları bu katmanda yer alır.
- [`Libra.Application`](Libra.Application/) kullanım senaryolarını yürütür. Command, query, validator, handler ve repository arayüzlerini içerir.
- [`Libra.Domain`](Libra.Domain/) entity’leri ve varlıkların kendi içinde koruduğu iş kurallarını barındırır.
- [`Libra.Infrastructure`](Libra.Infrastructure/) EF Core sorgularını, repository uygulamalarını, migration’ları ve e-posta gönderimini içerir.

Not: Projeyi çok fazla detaylandırmadım. Dediğim gibi amacım geliştirme mantığımın anlaşılmasıdır. O yüzden İade ve gecikme cezası akışlarını aldırmamanızı rica ediyorum.
