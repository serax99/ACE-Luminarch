-- Luminarch: coin shop. A pack for 102 items. See Luminarch/COIN-SHOP.md
DELETE FROM `weenie` WHERE `class_Id` = 4500443;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500443, 'lum4500443-largegreenpack', 21, '2027-01-01 00:00:00') /* Container */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500443, 1, 512)
     , (4500443, 3, 8)
     , (4500443, 5, 15)
     , (4500443, 6, 102)
     , (4500443, 7, 0)
     , (4500443, 8, 200)
     , (4500443, 9, 0)
     , (4500443, 16, 56)
     , (4500443, 19, 65)
     , (4500443, 93, 1044)
     , (4500443, 96, 2000);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500443, 22, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500443, 39, 1.75)
     , (4500443, 54, 0.5);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500443, 1, 'Large Green Pack')
     , (4500443, 16, 'A roomy pack that holds 102 items.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500443, 1, 33554769)
     , (4500443, 3, 536870932)
     , (4500443, 6, 67111919)
     , (4500443, 7, 268435867)
     , (4500443, 8, 100670386)
     , (4500443, 22, 872415275);
