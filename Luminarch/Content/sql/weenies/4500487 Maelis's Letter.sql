-- Luminarch: a letter of Maelis Thorne. See Luminarch/WEEKLY-DUNGEONS.md. Made by creature-tools/weekly.py
DELETE FROM `weenie` WHERE `class_Id` = 4500487;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500487, 'lum4500487-letter4500487', 8, '2027-01-02 00:00:00') /* Book */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500487, 1, 8192)
     , (4500487, 5, 5)
     , (4500487, 8, 5)
     , (4500487, 9, 0)
     , (4500487, 16, 8)
     , (4500487, 19, 0)
     , (4500487, 33, 0)
     , (4500487, 93, 1044);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500487, 22, True)
     , (4500487, 69, True);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500487, 1, 'Maelis''s Letter')
     , (4500487, 16, 'The ink is still wet in places.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500487, 1, 33554773)
     , (4500487, 3, 536870932)
     , (4500487, 8, 100667503)
     , (4500487, 22, 872415275);

INSERT INTO `weenie_properties_book` (`object_Id`, `max_Num_Pages`, `max_Num_Chars_Per_Page`)
VALUES (4500487, 5, 1000);

INSERT INTO `weenie_properties_book_page_data` (`object_Id`, `page_Id`, `author_Id`, `author_Name`, `author_Account`, `ignore_Author`, `page_Text`)
VALUES (4500487, 0, 4294967295, 'Maelis Thorne', 'prewritten', True, 'Traveler,

The maps are changing. There is a corridor on the page for Nevius Passage that I have never seen, and I know those pages better than my own kitchen. I sent someone to look. The corridor is there.

The new lines are in his hand. He always drew his doors with a little hook, so that they wouldn''t fall shut.')
     , (4500487, 1, 4294967295, 'Maelis Thorne', 'prewritten', True, 'NEVIUS PASSAGE
45.6S 21.7E

Every fisherman near the passage has a story about this one. The notch is from my grandfather''s oar, if you believe my grandfather. It has grown since then, and it has raised a family.

Mind your ankles.')
     , (4500487, 2, 4294967295, 'Maelis Thorne', 'prewritten', True, 'PLATED RIFTS
0.9S 85.8E

The tuskers there wear armor, and somebody has to hammer it. She does it herself, with her fists, while they are wearing it. Since last week they line up for it on their own.

Don''t let her take your measure.')
     , (4500487, 3, 4294967295, 'Maelis Thorne', 'prewritten', True, 'OLD TALISMAN DUNGEON
2.2S 85.5W

Everybody looked for the talisman, and nobody ever found it. The reason is simple. She was wearing it, and she was lying very still. She has stopped doing that.

The strongest only. Look at her hands, not at the jewel.')
     , (4500487, 4, 4294967295, 'Maelis Thorne', 'prewritten', True, 'I should tell you that my grandfather went out with a lantern nineteen years ago, to finish a map, and didn''t come home. We never found him.

One place is enough, as always.

- Maelis');
