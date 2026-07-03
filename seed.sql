DELETE FROM orders WHERE tailorId IN (SELECT id FROM tailors WHERE Name NOT LIKE N'%Malak%');
DELETE FROM bookings WHERE tailorId IN (SELECT id FROM tailors WHERE Name NOT LIKE N'%Malak%');
DELETE FROM ready_made_items WHERE tailorId IN (SELECT id FROM tailors WHERE Name NOT LIKE N'%Malak%');
DELETE FROM favorites WHERE tailorId IN (SELECT id FROM tailors WHERE Name NOT LIKE N'%Malak%');
DELETE FROM tailors WHERE Name NOT LIKE N'%Malak%';

INSERT INTO tailors (Name, City, Service, Price, Rate, Avatar, Bio, Email, Slug, IsSeeded)
VALUES 
(N'أناقة الخيط', N'عمان', N'فساتين, عبايات', 45, 4.8, 'https://images.unsplash.com/photo-1590059178553-9366cfc558c4?w=400&q=80', N'متخصصون في تفصيل فساتين السهرة الراقية والعبايات العصرية بدقة عالية.', 'thread@example.com', 'thread', 1),
(N'لمسة حرير', N'إربد', N'بدلات, تعديلات', 30, 4.5, 'https://images.unsplash.com/photo-1556905055-8f358a7a47b2?w=400&q=80', N'خبرة تمتد لأكثر من 15 عاماً في تفصيل البدلات الرجالية وإجراء التعديلات.', 'silk@example.com', 'silk', 1),
(N'إبرة و قماش', N'الزرقاء', N'تصاميم, عبايات', 35, 4.9, 'https://images.unsplash.com/photo-1537832816519-689ad163238b?w=400&q=80', N'تصاميم مخصصة حسب الطلب وتفصيل الزي الموحد والعبايات اليومية.', 'needle@example.com', 'needle', 1),
(N'دار التصميم', N'السلط', N'فساتين, تصاميم', 60, 4.7, 'https://images.unsplash.com/photo-1558769132-cb1fac084092?w=400&q=80', N'أزياء عصرية بلمسة تراثية أصيلة. تصاميم فريدة تناسب كافة المناسبات.', 'design@example.com', 'design', 1);
