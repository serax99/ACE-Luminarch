-- Luminarch: coin shop. A pack for 102 items. See Luminarch/COIN-SHOP.md
DELETE FROM `weenie` WHERE `class_Id` = 4500449;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500449, 'lum4500449-largetealpack', 21, '2027-01-01 00:00:00') /* Container */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500449, 1, 512)
     , (4500449, 3, 1)
     , (4500449, 5, 15)
     , (4500449, 6, 102)
     , (4500449, 7, 0)
     , (4500449, 8, 200)
     , (4500449, 9, 0)
     , (4500449, 16, 56)
     , (4500449, 19, 65)
     , (4500449, 93, 1044)
     , (4500449, 96, 2000);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500449, 22, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500449, 39, 1.75)
     , (4500449, 54, 0.5);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500449, 1, 'Large Teal Pack')
     , (4500449, 16, 'A roomy pack that holds 102 items.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500449, 1, 33554769)
     , (4500449, 3, 536870932)
     , (4500449, 6, 67111919)
     , (4500449, 7, 268435867)
     , (4500449, 8, 100670392)
     , (4500449, 22, 872415275);
