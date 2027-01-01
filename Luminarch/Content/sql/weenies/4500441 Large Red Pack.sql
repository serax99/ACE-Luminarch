-- Luminarch: coin shop. A pack for 102 items. See Luminarch/COIN-SHOP.md
DELETE FROM `weenie` WHERE `class_Id` = 4500441;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500441, 'lum4500441-largeredpack', 21, '2027-01-01 00:00:00') /* Container */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500441, 1, 512)
     , (4500441, 3, 14)
     , (4500441, 5, 15)
     , (4500441, 6, 102)
     , (4500441, 7, 0)
     , (4500441, 8, 200)
     , (4500441, 9, 0)
     , (4500441, 16, 56)
     , (4500441, 19, 65)
     , (4500441, 93, 1044)
     , (4500441, 96, 2000);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500441, 22, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500441, 39, 1.75)
     , (4500441, 54, 0.5);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500441, 1, 'Large Red Pack')
     , (4500441, 16, 'A roomy pack that holds 102 items.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500441, 1, 33554769)
     , (4500441, 3, 536870932)
     , (4500441, 6, 67111919)
     , (4500441, 7, 268435867)
     , (4500441, 8, 100670384)
     , (4500441, 22, 872415275);
