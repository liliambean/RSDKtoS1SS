namespace RSDKtoS1SS
{
    internal class Program
    {
        const int layoutWidth = 0x40;
        const int layoutHeight = 0x40;
        const int layoutSize = layoutWidth * layoutHeight;
        const int entitySize = 24;
        const int entityGap = entitySize / 2;

        const int offsetStartX = 0x2E0;
        const int offsetStartY = 0x2AC;
        // const int offsetInput = 0x7B;
        const int offsetInput = 0xE1;

        const string fileInput = "entities.bin";
        const string fileLayout = "layout.bin";
        const string fileCoords = "start.bin";

        const int startEntity = 0xFF;

        static readonly byte[][] entityMap = [
            // 00 Empty
            [0],
            // 01 Player Object
            [startEntity, startEntity],
            // 02 Special Setup
            [0],
            // 03 Debug Mode
            [0],
            // 04 Blue Block
            [0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09],
            // 05 Yellow Block
            [0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F, 0x10, 0x11, 0x12],
            // 06 Pink Block
            [0x13, 0x14, 0x15, 0x16, 0x17, 0x18, 0x19, 0x1A, 0x1B],
            // 07 Green Block
            [0x1C, 0x1D, 0x1E, 0x1F, 0x20, 0x21, 0x22, 0x23, 0x24],
            // 08 Red White Block
            [0x2C, 0, 0, 0, 0, 0],
            // 09 Up Down Block
            [0x29, 0x2A],
            // 0A Rotate Block
            [0x2B],
            // 0B Goal Block
            [0x27],
            // 0C Gem Block
            [0x2D, 0x2E, 0x2F, 0x30],
            // 0D Chaos Emerald
            [0x3B, 0x3C, 0x3D, 0x3E, 0x3F, 0x40, 0x28],
            // 0E Ring
            [0x3A],
            // 0F Bumper
            [0x25],
            // 10 1UP
            // 11 Warp Block
            // 12 Zone Block
            // 13 Ring Sparkle
            // 14 Tails Object
            // 15 Fade In
            // 16 Special Finish
            // 17 Music Event
            // 18 HUD
            // 19 Title Card
        ];

        static void Main(string[] args)
        {
            var layout = new byte[layoutSize];
            byte[] startCoords = null;

            using var input = new BinaryReader(File.OpenRead(fileInput));
            input.BaseStream.Seek(offsetInput, SeekOrigin.Begin);

            while (input.PeekChar() >= 0)
            {
                input.ReadInt16();
                byte entityType = input.ReadByte();
                byte propertyValue = input.ReadByte();
                input.ReadInt16();
                short x = input.ReadInt16();
                input.ReadInt16();
                short y = input.ReadInt16();

                byte targetValue = entityMap[entityType][propertyValue];

                if (targetValue == startEntity)
                {
                    if (startCoords != null) throw new Exception();
                    int targetX = x + offsetStartX;
                    int targetY = y + offsetStartY;
                    startCoords = [
                        (byte)(targetX >> 8), (byte)targetX,
                        (byte)(targetY >> 8), (byte)targetY,
                    ];
                }
                else if (targetValue != 0)
                {
                    int targetX = (x - entityGap) / entitySize;
                    int targetY = (y - entityGap) / entitySize;
                    int targetPos = layoutWidth * targetY + targetX;
                    if (layout[targetPos] != 0) throw new Exception();
                    layout[targetPos] = targetValue;
                }
            }

            if (startCoords == null) throw new Exception();
            File.WriteAllBytes(fileCoords, startCoords);
            File.WriteAllBytes(fileLayout, layout);
        }
    }
}
