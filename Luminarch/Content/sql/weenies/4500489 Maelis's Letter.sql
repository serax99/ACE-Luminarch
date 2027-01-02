-- Luminarch: a letter of Maelis Thorne. See Luminarch/WEEKLY-DUNGEONS.md. Made by creature-tools/weekly.py
DELETE FROM `weenie` WHERE `class_Id` = 4500489;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500489, 'lum4500489-letter4500489', 8, '2027-01-02 00:00:00') /* Book */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500489, 1, 8192)
     , (4500489, 5, 5)
     , (4500489, 8, 5)
     , (4500489, 9, 0)
     , (4500489, 16, 8)
     , (4500489, 19, 0)
     , (4500489, 33, 0)
     , (4500489, 93, 1044);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500489, 22, True)
     , (4500489, 69, True);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500489, 1, 'Maelis''s Letter')
     , (4500489, 16, 'The ink is still wet in places.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500489, 1, 33554773)
     , (4500489, 3, 536870932)
     , (4500489, 8, 100667503)
     , (4500489, 22, 872415275);

INSERT INTO `weenie_properties_book` (`object_Id`, `max_Num_Pages`, `max_Num_Chars_Per_Page`)
VALUES (4500489, 5, 1000);

INSERT INTO `weenie_properties_book_page_data` (`object_Id`, `page_Id`, `author_Id`, `author_Name`, `author_Account`, `ignore_Author`, `page_Text`)
VALUES (4500489, 0, 4294967295, 'Maelis Thorne', 'prewritten', True, 'Traveler,

They hear humming now. All of them do, in all three places, always from around the next corner. I asked a young man to hum it for me.

I knew the tune before he had finished the first line. It has no name. He made it up, for a child who was afraid of cellars.')
     , (4500489, 1, 4294967295, 'Maelis Thorne', 'prewritten', True, 'THIEF TRAIL
39.7S 81.7E

The dead on this trail were robbed so often that they have hired a banderling to stop it. He takes his pay out of their pockets. They seem to find this fair.

Count your coins before you go in, and again when you come out.')
     , (4500489, 2, 4294967295, 'Maelis Thorne', 'prewritten', True, 'CHAPEL OF MOWEN
3.1N 93.7E

There is a man in there who preaches to tuskers. They used to shuffle and scratch. Now they know the responses. He told my scout that he has been promised a much larger congregation.

Leave before the collection.')
     , (4500489, 3, 4294967295, 'Maelis Thorne', 'prewritten', True, 'TUMEROK DUNGEON
9.6S 63.0W

They buried him with his drums, which is an honor, and under nine slabs, which isn''t. The drums have started again. The slabs are leaning against the wall, in order of size.

Bring everybody you trust.')
     , (4500489, 4, 4294967295, 'Maelis Thorne', 'prewritten', True, 'There is one page left in the book after these.

Visit any of the three. I will be at my table. I find that I would rather not read ahead.

- Maelis');
