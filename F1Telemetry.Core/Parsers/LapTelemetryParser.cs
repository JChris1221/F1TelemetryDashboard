using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Telemetry.Core.Parsers
{
    using F1Telemetry.Core.Enums;
    using F1Telemetry.Core.Models;
    using System;
    using System.Buffers.Binary;

    internal static class LapDataParser
    {
        private const int HeaderSize = 29;
        private const int CarCount = 22;
        private const int LapDataSize = 57;

        private const int PacketSize =
            HeaderSize + (CarCount * LapDataSize) + 2;

        public static LapTelemetryPacket Parse(
            ReadOnlySpan<byte> data,
            F1PacketHeader header)
        {
            if (data.Length != PacketSize)
            {
                throw new ArgumentException(
                    $"Invalid Lap Data packet size. " +
                    $"Expected {PacketSize} bytes, received {data.Length} bytes."
                );
            }

            if (header.PacketId != (byte)F1PacketType.LapData)
            {
                throw new ArgumentException(
                    "Invalid packet type. Expected Lap Data packet."
                );
            }

            int offset = HeaderSize;

            LapData[] cars = new LapData[CarCount];

            for (int i = 0; i < CarCount; i++)
            {
                cars[i] = ParseCarLapData(data, ref offset);
            }

            byte timeTrialPBCarIndex = ReadByte(data, ref offset);
            byte timeTrialRivalCarIndex = ReadByte(data, ref offset);

            return new LapTelemetryPacket(
                header,
                cars,
                timeTrialPBCarIndex,
                timeTrialRivalCarIndex
            );
        }

        private static LapData ParseCarLapData(
            ReadOnlySpan<byte> data,
            ref int offset)
        {
            return new LapData(
                LastLapTimeInMs:
                    ReadUInt32(data, ref offset),

                CurrentLapTimeInMs:
                    ReadUInt32(data, ref offset),

                Sector1TimeMsPart:
                    ReadUInt16(data, ref offset),

                Sector1TimeMinutesPart:
                    ReadByte(data, ref offset),

                Sector2TimeMsPart:
                    ReadUInt16(data, ref offset),

                Sector2TimeMinutesPart:
                    ReadByte(data, ref offset),

                DeltaToCarInFrontMsPart:
                    ReadUInt16(data, ref offset),

                DeltaToCarInFrontMinutesPart:
                    ReadByte(data, ref offset),

                DeltaToRaceLeaderMsPart:
                    ReadUInt16(data, ref offset),

                DeltaToRaceLeaderMinutesPart:
                    ReadByte(data, ref offset),

                LapDistance:
                    ReadSingle(data, ref offset),

                TotalDistance:
                    ReadSingle(data, ref offset),

                SafetyCarDelta:
                    ReadSingle(data, ref offset),

                CarPosition:
                    ReadByte(data, ref offset),

                CurrentLapNum:
                    ReadByte(data, ref offset),

                PitStatus:
                    ReadByte(data, ref offset),

                NumPitStops:
                    ReadByte(data, ref offset),

                Sector:
                    ReadByte(data, ref offset),

                CurrentLapInvalid:
                    ReadByte(data, ref offset),

                Penalties:
                    ReadByte(data, ref offset),

                TotalWarnings:
                    ReadByte(data, ref offset),

                CornerCuttingWarnings:
                    ReadByte(data, ref offset),

                NumUnservedDriveThroughPens:
                    ReadByte(data, ref offset),

                NumUnservedStopGoPens:
                    ReadByte(data, ref offset),

                GridPosition:
                    ReadByte(data, ref offset),

                DriverStatus:
                    ReadByte(data, ref offset),

                ResultStatus:
                    ReadByte(data, ref offset),

                PitLaneTimerActive:
                    ReadByte(data, ref offset),

                PitLaneTimeInLaneInMs:
                    ReadUInt16(data, ref offset),

                PitStopTimerInMs:
                    ReadUInt16(data, ref offset),

                PitStopShouldServePen:
                    ReadByte(data, ref offset),

                SpeedTrapFastestSpeed:
                    ReadSingle(data, ref offset),

                SpeedTrapFastestLap:
                    ReadByte(data, ref offset)
            );
        }

        private static byte ReadByte(
            ReadOnlySpan<byte> data,
            ref int offset)
        {
            return data[offset++];
        }

        private static ushort ReadUInt16(
            ReadOnlySpan<byte> data,
            ref int offset)
        {
            ushort value =
                BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(offset, 2));

            offset += 2;

            return value;
        }

        private static uint ReadUInt32(
            ReadOnlySpan<byte> data,
            ref int offset)
        {
            uint value =
                BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(offset, 4));

            offset += 4;

            return value;
        }

        private static float ReadSingle(
            ReadOnlySpan<byte> data,
            ref int offset)
        {
            float value =
                BinaryPrimitives.ReadSingleLittleEndian(data.Slice(offset, 4));

            offset += 4;

            return value;
        }
    }
}
