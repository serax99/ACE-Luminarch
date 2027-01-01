-- Luminarch: coin shop. A pack for 102 items. See Luminarch/COIN-SHOP.md
DELETE FROM `weenie` WHERE `class_Id` = 4500445;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500445, 'lum4500445-largeblackpack', 21, '2027-01-01 00:00:00') /* Container */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500445, 1, 512)
     , (4500445, 3, 39)
     , (4500445, 5, 15)
     , (4500445, 6, 102)
     , (4500445, 7, 0)
     , (4500445, 8, 200)
     , (4500445, 9, 0)
     , (4500445, 16, 56)
     , (4500445, 19, 65)
     , (4500445, 93, 1044)
     , (4500445, 96, 2000);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500445, 22, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500445, 39, 1.75)
     , (4500445, 54, 0.5);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500445, 1, 'Large Black Pack')
     , (4500445, 16, 'A roomy pack that holds 102 items.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500445, 1, 33554769)
     , (4500445, 3, 536870932)
     , (4500445, 6, 67111919)
     , (4500445, 7, 268435867)
     , (4500445, 8, 100670388)
     , (4500445, 22, 872415275);
