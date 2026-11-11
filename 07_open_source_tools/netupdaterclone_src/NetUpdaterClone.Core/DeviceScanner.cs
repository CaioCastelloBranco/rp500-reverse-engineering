using System;
using System.Collections.Generic;
using System.Threading;

namespace NetUpdaterClone.Core;

public sealed class DeviceScanner
{
	public static List<MidiTargetDevice> Scan(List<ProductInfo> products, Action<string> statusCallback = null, CancellationToken ct = default(CancellationToken))
	{
		List<MidiTargetDevice> list = new List<MidiTargetDevice>();
		List<string> list2 = MidiPorts.InputNames();
		List<string> list3 = MidiPorts.OutputNames();
		UpdateLog.Write($"--- Scan: {products.Count} products from XML ---");
		UpdateLog.Write($"MIDI input devices ({list2.Count}):");
		for (int i = 0; i < list2.Count; i++)
		{
			UpdateLog.Write($"  in[{i}] = \"{list2[i]}\"");
		}
		UpdateLog.Write($"MIDI output devices ({list3.Count}):");
		for (int j = 0; j < list3.Count; j++)
		{
			UpdateLog.Write($"  out[{j}] = \"{list3[j]}\"");
		}
		foreach (ProductInfo product in products)
		{
			ct.ThrowIfCancellationRequested();
			UpdateLog.Write($"Product \"{product.Name}\": family=0x{product.FamilyId:X2} productId=0x{product.ProductId:X2} updateProductId=0x{product.UpdateProductId:X2} brand={product.BrandId} ports={product.Ports.Count}");
			foreach (PortInfo port in product.Ports)
			{
				UpdateLog.Write($"  Port \"{port.Name}\" count={port.Count}");
				int num = 0;
				if (num >= port.Count)
				{
					break;
				}
				for (int k = 0; k < list2.Count; k++)
				{
					ct.ThrowIfCancellationRequested();
					if (list2[k].IndexOf(port.Name, StringComparison.OrdinalIgnoreCase) < 0)
					{
						continue;
					}
					UpdateLog.Write($"    in[{k}] \"{list2[k]}\" matches port name");
					int num2 = MidiPorts.IndexOfName(list3, port.Name);
					if (num2 < 0)
					{
						UpdateLog.Write("    ...but no MIDI output device matches \"" + port.Name + "\"");
						continue;
					}
					UpdateLog.Write($"    out[{num2}] \"{list3[num2]}\" matches port name");
					statusCallback?.Invoke("Identifying devices... (" + port.Name + ")");
					MidiTargetDevice midiTargetDevice = new MidiTargetDevice(product, k, num2);
					try
					{
						if (midiTargetDevice.Identify())
						{
							list.Add(midiTargetDevice);
							num++;
							UpdateLog.Write($"    IDENTIFIED: id=\"{midiTargetDevice.DisplayId}\" version=\"{midiTargetDevice.CurrentVersion}\" updateMode={midiTargetDevice.InUpdateMode}");
						}
						else
						{
							UpdateLog.Write("    identify() returned false");
							midiTargetDevice.Dispose();
						}
					}
					catch (CommException ex)
					{
						UpdateLog.Write("    identify FAILED: " + ex.GetType().Name + ": " + ex.Message);
						midiTargetDevice.Dispose();
					}
					catch (InvalidOperationException ex2)
					{
						UpdateLog.Write("    identify FAILED: " + ex2.GetType().Name + ": " + ex2.Message);
						midiTargetDevice.Dispose();
					}
					if (num >= port.Count)
					{
						break;
					}
				}
			}
		}
		UpdateLog.Write($"--- Scan complete: {list.Count} device(s) found ---");
		return list;
	}
}
