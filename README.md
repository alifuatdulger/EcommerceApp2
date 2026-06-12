# EcommerceApp2

Piri Reis Üniversitesi Yazılım Test ve Kalitesi dersi,C# dilinde yazılmış ,EcommerceApp2 projesidir.Ali Fuat Dülger tarafından hazırlanmıştır.





Proje Konusu



Bu projede C# ve NUnit kullanılarak geliştirilmiş bir E-Ticaret sistemi bulunmaktadır.



Sistem özellikleri:



\* Ürün seçme

\* Sepete ürün ekleme

\* Sipariş verme

\* Ödeme yapma

\* Stok kontrolü

\* İndirim uygulama

\* Minimum sipariş tutarı kontrolü



Projenin amacı, sistem içerisine bilerek yerleştirilen hataların (bug) farklı test yöntemleri ile tespit edilmesidir.







Kullanılan Test Türleri



1\. White Box Test (Unit Test)



Kodun iç yapısı bilinerek yapılan testlerdir.



Test edilen bileşenler:



\* Product

\* Cart

\* OrderService



Amaç:



Kod içerisindeki mantıksal hataları tespit etmektir.





2\. Black Box Test



Kodun iç yapısı bilinmeden giriş ve çıkışlara göre yapılan testlerdir.



Örnekler:



\* Yetersiz ödeme

\* Stok kontrolü

\* Minimum sipariş tutarı



Amaç:



Sistemin kullanıcı açısından doğru çalışıp çalışmadığını doğrulamaktır.





3\. Gray Box Test



Sistemin belirli bölümleri hakkında bilgi sahibi olunarak yapılan testlerdir.



Örnekler:



\* Cart içerisindeki +10 ücret bug'ı

\* Discount hesaplama bug'ı



Amaç:



Bilinen sistem davranışlarının doğrulanmasıdır.







4\. Integration Test



Sistemin farklı bileşenlerinin birlikte çalışması test edilmiştir.



Akış:



Product → Cart → OrderService



Amaç:



Tüm modüllerin birlikte çalışmasını doğrulamaktır.







Equivalence Partitioning (EP)



Sistem girişleri geçerli ve geçersiz gruplara ayrılmıştır.



Minimum Sipariş Tutarı



Geçersiz Grup:



\* 0 - 99 TL



Geçerli Grup:



\* 100 TL ve üzeri



İndirim Sistemi



Geçersiz Grup:



\* 0 - 999 TL



Geçerli Grup:



\* 1000 TL ve üzeri







Boundary Value Analysis (BVA)



Sınır değerler kullanılarak test yapılmıştır.



Minimum Sipariş



\* 99 TL

\* 100 TL

\* 101 TL



İndirim Limiti



\* 999 TL

\* 1000 TL

\* 1001 TL



Stok Kontrolü



\* 0

\* 1

\* 2







STLC (Software Testing Life Cycle)



1\. Requirement Analysis



E-ticaret sistemi gereksinimleri analiz edilmiştir.



2\. Test Planning



Test stratejileri ve test türleri belirlenmiştir.



3\. Test Design



Test senaryoları hazırlanmıştır.



4\. Test Execution



NUnit ile testler çalıştırılmıştır.



5\. Test Reporting



Başarılı ve başarısız testler raporlanmıştır.







Test Sonuçları



Toplam Test Sayısı: 30



Passed: 22



Failed: 8







Tespit Edilen Bug Listesi



Bug 1 - Product Stok Kontrolü



Kod:



return Stock > quantity;



Hata:



Stok miktarı sipariş miktarına eşit olduğunda ürün mevcut kabul edilmemektedir.



Doğrusu:



return Stock >= quantity;







Bug 2 - Cart Toplam Tutar Hesabı



Kod:



return Products.Sum(x => x.Price) + 10;



Hata:



Toplam tutara gereksiz +10 ücret eklenmektedir.







Bug 3 - Payment Kontrolü



Kod:



if (paymentAmount > total)



Hata:



Ödeme tutarı toplam tutara eşit olduğunda sipariş başarısız olmaktadır.



Doğrusu:



if (paymentAmount >= total)







Bug 4 - Discount Hesaplama



Kod:



return total \* 0.50m;



Hata:



%10 yerine %50 indirim uygulanmaktadır.







Bug 5 - Minimum Sipariş Kontrolü



Kod:



if (total < 50)



Hata:



Minimum sipariş tutarı 100 TL olması gerekirken 50 TL olarak kontrol edilmektedir.







Bug 6 - Stok Kontrolü



Kod:



if (product.Stock < 0)



Hata:



0 stoklu ürünlerin sipariş edilmesine izin verilmektedir.







Hata Kavramları



Error



Yazılımcının yaptığı düşünsel veya mantıksal hatadır.



Örnek:



İndirim oranının yanlış belirlenmesi.



Fault



Kod içerisinde bulunan yanlış implementasyondur.



Örnek:



return total \* 0.50m;



Failure



Programın beklenen sonucu üretememesidir.



Örnek:



%10 yerine %50 indirim uygulanması.



Defect / Bug



Sistemin hatalı davranış göstermesidir.



Örnek:



0 stoklu ürünün sipariş edilebilmesi.







Test Stratejileri



Agile Testing



Yazılım geliştirme süreci boyunca sürekli test yapılmasıdır.



Risk-Based Testing



Risk seviyesi yüksek modüllere öncelik verilmesidir.



Bu projede:



\* Ödeme

\* Sipariş

\* Stok



modülleri yüksek riskli kabul edilmiştir.



Regression Testing



Yeni özellikler eklendikten sonra mevcut özelliklerin tekrar test edilmesidir.



Bu projede:



\* Discount

\* Stok kontrolü

\* Minimum sipariş



özellikleri eklendikten sonra mevcut testler tekrar çalıştırılmıştır.







Sonuç



Bu projede White Box, Black Box, Gray Box ve Integration Test yöntemleri uygulanmıştır.



Toplam 30 test senaryosu çalıştırılmıştır.



Sistem içerisine bilerek yerleştirilen hatalar başarılı şekilde tespit edilmiş ve raporlanmıştır.



Bu çalışma ile yazılım test süreçleri, test tasarım teknikleri ve hata yönetimi kavramları uygulamalı olarak incelenmiştir.



