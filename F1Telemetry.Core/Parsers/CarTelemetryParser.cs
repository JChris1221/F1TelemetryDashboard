using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Telemetry.Core.Parsers
{
    using F1Telemetry.Core.Enums;
    using F1Telemetry.Core.Models;
    using System.Buffers.Binary;

    public static class CarTelemetryParser
    {
        private const int HeaderSize = 29;
        private const int CarCount = 22;
        private const int CarTelemetryDataSize = 60;
        private const int PacketSize = 1352;

        public static CarTelemetryPacket Parse(
            ReadOnlySpan<byte> data,
            F1PacketHeader header)
        {
            if (data.Length != PacketSize)
                throw new ArgumentException(
                    $"Invalid Car Telemetry packet size. Expected {PacketSize}, received {data.Length}."
                );

            if (header.PacketId != (byte)F1PacketType.CarTelemetry)
                throw new ArgumentException("Packet is not Car Telemetry.");

            var cars = new CarTelemetryData[CarCount];

            for (int i = 0; i < CarCount; i++)
            {
                int offset = HeaderSize + (i * CarTelemetryDataSize);

                cars[i] = ParseCarData(data, offset);
            }

            int footerOffset = HeaderSize + (CarCount * CarTelemetryDataSize);

            byte mfdPanelIndex = data[footerOffset];
            byte mfdPanelIndexSecondary = data[footerOffset + 1];
            sbyte suggestedGear = unchecked((sbyte)data[footerOffset + 2]);

            return new CarTelemetryPacket(
                Header: header,
                Cars: cars,
                MfdPanelIndex: mfdPanelIndex,
                MfdPanelIndexSecondaryPlayer: mfdPanelIndexSecondary,
                SuggestedGear: suggestedGear
            );
        }

        private static CarTelemetryData ParseCarData(
            ReadOnlySpan<byte> data,
            int offset)
        {
            ushort speed = ReadUInt16(data, ref offset);

            float throttle = ReadSingle(data, ref offset);
            float steer = ReadSingle(data, ref offset);
            float brake = ReadSingle(data, ref offset);

            byte clutch = ReadByte(data, ref offset);
            sbyte gear = unchecked((sbyte)ReadByte(data, ref offset));

            ushort engineRPM = ReadUInt16(data, ref offset);

            byte drs = ReadByte(data, ref offset);
            byte revLightsPercent = ReadByte(data, ref offset);

            ushort revLightsBitValue = ReadUInt16(data, ref offset);

            ushort[] brakesTemperature = ReadUInt16Array(data, ref offset, 4);

            byte[] tyresSurfaceTemperature = ReadByteArray(data, ref offset, 4);
            byte[] tyresInnerTemperature = ReadByteArray(data, ref offset, 4);

            ushort engineTemperature = ReadUInt16(data, ref offset);

            float[] tyresPressure = ReadSingleArray(data, ref offset, 4);

            byte[] surfaceType = ReadByteArray(data, ref offset, 4);

            return new CarTelemetryData(
                Speed: speed,
                Throttle: throttle,
                Steer: steer,
                Brake: brake,
                Clutch: clutch,
                Gear: gear,
                EngineRPM: engineRPM,
                Drs: drs,
                RevLightsPercent: revLightsPercent,
                RevLightsBitValue: revLightsBitValue,
                BrakesTemperature: brakesTemperature,
                TyresSurfaceTemperature: tyresSurfaceTemperature,
                TyresInnerTemperature: tyresInnerTemperature,
                EngineTemperature: engineTemperature,
                TyresPressure: tyresPressure,
                SurfaceType: surfaceType
            );
        }

        private static byte ReadByte(ReadOnlySpan<byte> data, ref int offset)
        {
            return data[offset++];
        }

        private static ushort ReadUInt16(ReadOnlySpan<byte> data, ref int offset)
        {
            ushort value = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(offset, 2));
            offset += 2;
            return value;
        }

        private static float ReadSingle(ReadOnlySpan<byte> data, ref int offset)
        {
            float value = BinaryPrimitives.ReadSingleLittleEndian(data.Slice(offset, 4));
            offset += 4;
            return value;
        }

        private static byte[] ReadByteArray(
            ReadOnlySpan<byte> data,
            ref int offset,
            int count)
        {
            byte[] values = data.Slice(offset, count).ToArray();
            offset += count;
            return values;
        }

        private static ushort[] ReadUInt16Array(
            ReadOnlySpan<byte> data,
            ref int offset,
            int count)
        {
            ushort[] values = new ushort[count];

            for (int i = 0; i < count; i++)
                values[i] = ReadUInt16(data, ref offset);

            return values;
        }

        private static float[] ReadSingleArray(
            ReadOnlySpan<byte> data,
            ref int offset,
            int count)
        {
            float[] values = new float[count];

            for (int i = 0; i < count; i++)
                values[i] = ReadSingle(data, ref offset);

            return values;
        }
    }
}
