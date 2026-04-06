; ModuleID = 'compressed_assemblies.arm64-v8a.ll'
source_filename = "compressed_assemblies.arm64-v8a.ll"
target datalayout = "e-m:e-i8:8:32-i16:16:32-i64:64-i128:128-n32:64-S128"
target triple = "aarch64-unknown-linux-android21"

%struct.CompressedAssemblyDescriptor = type {
	i32, ; uint32_t uncompressed_file_size
	i1, ; bool loaded
	i32 ; uint32_t buffer_offset
}

@compressed_assembly_count = dso_local local_unnamed_addr constant i32 203, align 4

@compressed_assembly_descriptors = dso_local local_unnamed_addr global [203 x %struct.CompressedAssemblyDescriptor] [
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 0; uint32_t buffer_offset
	}, ; 0: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15416, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 15392; uint32_t buffer_offset
	}, ; 1: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 30808; uint32_t buffer_offset
	}, ; 2: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 46200; uint32_t buffer_offset
	}, ; 3: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 61592; uint32_t buffer_offset
	}, ; 4: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 76984; uint32_t buffer_offset
	}, ; 5: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 92376; uint32_t buffer_offset
	}, ; 6: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 107768; uint32_t buffer_offset
	}, ; 7: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 123160; uint32_t buffer_offset
	}, ; 8: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 138552; uint32_t buffer_offset
	}, ; 9: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 153944; uint32_t buffer_offset
	}, ; 10: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15416, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 169336; uint32_t buffer_offset
	}, ; 11: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 184752; uint32_t buffer_offset
	}, ; 12: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15416, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 200144; uint32_t buffer_offset
	}, ; 13: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 215560; uint32_t buffer_offset
	}, ; 14: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 230952; uint32_t buffer_offset
	}, ; 15: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 246344; uint32_t buffer_offset
	}, ; 16: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 261736; uint32_t buffer_offset
	}, ; 17: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15416, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 277128; uint32_t buffer_offset
	}, ; 18: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15384, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 292544; uint32_t buffer_offset
	}, ; 19: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 307928; uint32_t buffer_offset
	}, ; 20: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 323320; uint32_t buffer_offset
	}, ; 21: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 338712; uint32_t buffer_offset
	}, ; 22: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 354104; uint32_t buffer_offset
	}, ; 23: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 369496; uint32_t buffer_offset
	}, ; 24: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15416, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 384888; uint32_t buffer_offset
	}, ; 25: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 400304; uint32_t buffer_offset
	}, ; 26: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15384, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 415696; uint32_t buffer_offset
	}, ; 27: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 431080; uint32_t buffer_offset
	}, ; 28: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 446472; uint32_t buffer_offset
	}, ; 29: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 461864; uint32_t buffer_offset
	}, ; 30: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 477256; uint32_t buffer_offset
	}, ; 31: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 492648; uint32_t buffer_offset
	}, ; 32: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 15392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 508040; uint32_t buffer_offset
	}, ; 33: Microsoft.Maui.Controls.resources
	%struct.CompressedAssemblyDescriptor {
		i32 5632, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 523432; uint32_t buffer_offset
	}, ; 34: PdfSharpCore.resources
	%struct.CompressedAssemblyDescriptor {
		i32 6144, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 529064; uint32_t buffer_offset
	}, ; 35: _Microsoft.Android.Resource.Designer
	%struct.CompressedAssemblyDescriptor {
		i32 347136, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 535208; uint32_t buffer_offset
	}, ; 36: ExCSS
	%struct.CompressedAssemblyDescriptor {
		i32 336384, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 882344; uint32_t buffer_offset
	}, ; 37: FFImageLoading.Maui
	%struct.CompressedAssemblyDescriptor {
		i32 417280, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 1218728; uint32_t buffer_offset
	}, ; 38: Google.Api.CommonProtos
	%struct.CompressedAssemblyDescriptor {
		i32 78848, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 1636008; uint32_t buffer_offset
	}, ; 39: Google.Api.Gax
	%struct.CompressedAssemblyDescriptor {
		i32 192512, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 1714856; uint32_t buffer_offset
	}, ; 40: Google.Api.Gax.Grpc
	%struct.CompressedAssemblyDescriptor {
		i32 81920, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 1907368; uint32_t buffer_offset
	}, ; 41: Google.Apis
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 1989288; uint32_t buffer_offset
	}, ; 42: Google.Apis.Auth.PlatformServices
	%struct.CompressedAssemblyDescriptor {
		i32 209408, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 1994408; uint32_t buffer_offset
	}, ; 43: Google.Apis.Auth
	%struct.CompressedAssemblyDescriptor {
		i32 78848, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 2203816; uint32_t buffer_offset
	}, ; 44: Google.Apis.Core
	%struct.CompressedAssemblyDescriptor {
		i32 171520, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 2282664; uint32_t buffer_offset
	}, ; 45: Google.Cloud.Firestore
	%struct.CompressedAssemblyDescriptor {
		i32 287232, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 2454184; uint32_t buffer_offset
	}, ; 46: Google.Cloud.Firestore.V1
	%struct.CompressedAssemblyDescriptor {
		i32 34816, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 2741416; uint32_t buffer_offset
	}, ; 47: Google.Cloud.Location
	%struct.CompressedAssemblyDescriptor {
		i32 62464, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 2776232; uint32_t buffer_offset
	}, ; 48: Google.LongRunning
	%struct.CompressedAssemblyDescriptor {
		i32 355328, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 2838696; uint32_t buffer_offset
	}, ; 49: Google.Protobuf
	%struct.CompressedAssemblyDescriptor {
		i32 9216, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 3194024; uint32_t buffer_offset
	}, ; 50: Grpc.Auth
	%struct.CompressedAssemblyDescriptor {
		i32 34304, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 3203240; uint32_t buffer_offset
	}, ; 51: Grpc.Core.Api
	%struct.CompressedAssemblyDescriptor {
		i32 240128, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 3237544; uint32_t buffer_offset
	}, ; 52: Grpc.Net.Client
	%struct.CompressedAssemblyDescriptor {
		i32 6656, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 3477672; uint32_t buffer_offset
	}, ; 53: Grpc.Net.Common
	%struct.CompressedAssemblyDescriptor {
		i32 28672, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 3484328; uint32_t buffer_offset
	}, ; 54: HarfBuzzSharp
	%struct.CompressedAssemblyDescriptor {
		i32 774656, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 3513000; uint32_t buffer_offset
	}, ; 55: LiveChartsCore
	%struct.CompressedAssemblyDescriptor {
		i32 133632, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 4287656; uint32_t buffer_offset
	}, ; 56: LiveChartsCore.SkiaSharpView
	%struct.CompressedAssemblyDescriptor {
		i32 365056, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 4421288; uint32_t buffer_offset
	}, ; 57: LiveChartsCore.SkiaSharpView.Maui
	%struct.CompressedAssemblyDescriptor {
		i32 72704, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 4786344; uint32_t buffer_offset
	}, ; 58: Microcharts.Maui
	%struct.CompressedAssemblyDescriptor {
		i32 14848, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 4859048; uint32_t buffer_offset
	}, ; 59: Microsoft.Extensions.Configuration
	%struct.CompressedAssemblyDescriptor {
		i32 6144, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 4873896; uint32_t buffer_offset
	}, ; 60: Microsoft.Extensions.Configuration.Abstractions
	%struct.CompressedAssemblyDescriptor {
		i32 46080, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 4880040; uint32_t buffer_offset
	}, ; 61: Microsoft.Extensions.DependencyInjection
	%struct.CompressedAssemblyDescriptor {
		i32 26112, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 4926120; uint32_t buffer_offset
	}, ; 62: Microsoft.Extensions.DependencyInjection.Abstractions
	%struct.CompressedAssemblyDescriptor {
		i32 19456, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 4952232; uint32_t buffer_offset
	}, ; 63: Microsoft.Extensions.Logging
	%struct.CompressedAssemblyDescriptor {
		i32 29696, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 4971688; uint32_t buffer_offset
	}, ; 64: Microsoft.Extensions.Logging.Abstractions
	%struct.CompressedAssemblyDescriptor {
		i32 17408, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 5001384; uint32_t buffer_offset
	}, ; 65: Microsoft.Extensions.Options
	%struct.CompressedAssemblyDescriptor {
		i32 9216, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 5018792; uint32_t buffer_offset
	}, ; 66: Microsoft.Extensions.Primitives
	%struct.CompressedAssemblyDescriptor {
		i32 1868344, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 5028008; uint32_t buffer_offset
	}, ; 67: Microsoft.Maui.Controls
	%struct.CompressedAssemblyDescriptor {
		i32 128032, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 6896352; uint32_t buffer_offset
	}, ; 68: Microsoft.Maui.Controls.Xaml
	%struct.CompressedAssemblyDescriptor {
		i32 778752, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 7024384; uint32_t buffer_offset
	}, ; 69: Microsoft.Maui
	%struct.CompressedAssemblyDescriptor {
		i32 66048, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 7803136; uint32_t buffer_offset
	}, ; 70: Microsoft.Maui.Essentials
	%struct.CompressedAssemblyDescriptor {
		i32 207392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 7869184; uint32_t buffer_offset
	}, ; 71: Microsoft.Maui.Graphics
	%struct.CompressedAssemblyDescriptor {
		i32 712464, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 8076576; uint32_t buffer_offset
	}, ; 72: Newtonsoft.Json
	%struct.CompressedAssemblyDescriptor {
		i32 196096, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 8789040; uint32_t buffer_offset
	}, ; 73: PdfSharpCore
	%struct.CompressedAssemblyDescriptor {
		i32 204800, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 8985136; uint32_t buffer_offset
	}, ; 74: ICSharpCode.SharpZipLib
	%struct.CompressedAssemblyDescriptor {
		i32 165376, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 9189936; uint32_t buffer_offset
	}, ; 75: ShimSkiaSharp
	%struct.CompressedAssemblyDescriptor {
		i32 367616, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 9355312; uint32_t buffer_offset
	}, ; 76: SixLabors.Fonts
	%struct.CompressedAssemblyDescriptor {
		i32 1229824, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 9722928; uint32_t buffer_offset
	}, ; 77: SixLabors.ImageSharp
	%struct.CompressedAssemblyDescriptor {
		i32 133632, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 10952752; uint32_t buffer_offset
	}, ; 78: SkiaSharp
	%struct.CompressedAssemblyDescriptor {
		i32 24136, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 11086384; uint32_t buffer_offset
	}, ; 79: SkiaSharp.HarfBuzz
	%struct.CompressedAssemblyDescriptor {
		i32 50224, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 11110520; uint32_t buffer_offset
	}, ; 80: SkiaSharp.Views.Android
	%struct.CompressedAssemblyDescriptor {
		i32 26152, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 11160744; uint32_t buffer_offset
	}, ; 81: SkiaSharp.Views.Maui.Controls
	%struct.CompressedAssemblyDescriptor {
		i32 33864, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 11186896; uint32_t buffer_offset
	}, ; 82: SkiaSharp.Views.Maui.Core
	%struct.CompressedAssemblyDescriptor {
		i32 107520, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 11220760; uint32_t buffer_offset
	}, ; 83: SQLite-net
	%struct.CompressedAssemblyDescriptor {
		i32 5632, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 11328280; uint32_t buffer_offset
	}, ; 84: SQLitePCLRaw.batteries_v2
	%struct.CompressedAssemblyDescriptor {
		i32 51200, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 11333912; uint32_t buffer_offset
	}, ; 85: SQLitePCLRaw.core
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 11385112; uint32_t buffer_offset
	}, ; 86: SQLitePCLRaw.lib.e_sqlite3.android
	%struct.CompressedAssemblyDescriptor {
		i32 36864, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 11390232; uint32_t buffer_offset
	}, ; 87: SQLitePCLRaw.provider.e_sqlite3
	%struct.CompressedAssemblyDescriptor {
		i32 538624, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 11427096; uint32_t buffer_offset
	}, ; 88: Svg.Custom
	%struct.CompressedAssemblyDescriptor {
		i32 157696, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 11965720; uint32_t buffer_offset
	}, ; 89: Svg.Model
	%struct.CompressedAssemblyDescriptor {
		i32 35840, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 12123416; uint32_t buffer_offset
	}, ; 90: Svg.Skia
	%struct.CompressedAssemblyDescriptor {
		i32 1112720, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 12159256; uint32_t buffer_offset
	}, ; 91: System.Linq.Async
	%struct.CompressedAssemblyDescriptor {
		i32 59392, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 13271976; uint32_t buffer_offset
	}, ; 92: Xamarin.AndroidX.Activity
	%struct.CompressedAssemblyDescriptor {
		i32 534016, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 13331368; uint32_t buffer_offset
	}, ; 93: Xamarin.AndroidX.AppCompat
	%struct.CompressedAssemblyDescriptor {
		i32 16384, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 13865384; uint32_t buffer_offset
	}, ; 94: Xamarin.AndroidX.AppCompat.AppCompatResources
	%struct.CompressedAssemblyDescriptor {
		i32 76288, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 13881768; uint32_t buffer_offset
	}, ; 95: Xamarin.AndroidX.Browser
	%struct.CompressedAssemblyDescriptor {
		i32 16384, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 13958056; uint32_t buffer_offset
	}, ; 96: Xamarin.AndroidX.CardView
	%struct.CompressedAssemblyDescriptor {
		i32 19456, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 13974440; uint32_t buffer_offset
	}, ; 97: Xamarin.AndroidX.Collection.Jvm
	%struct.CompressedAssemblyDescriptor {
		i32 72192, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 13993896; uint32_t buffer_offset
	}, ; 98: Xamarin.AndroidX.CoordinatorLayout
	%struct.CompressedAssemblyDescriptor {
		i32 543232, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 14066088; uint32_t buffer_offset
	}, ; 99: Xamarin.AndroidX.Core
	%struct.CompressedAssemblyDescriptor {
		i32 24576, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 14609320; uint32_t buffer_offset
	}, ; 100: Xamarin.AndroidX.CursorAdapter
	%struct.CompressedAssemblyDescriptor {
		i32 9728, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 14633896; uint32_t buffer_offset
	}, ; 101: Xamarin.AndroidX.CustomView
	%struct.CompressedAssemblyDescriptor {
		i32 43008, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 14643624; uint32_t buffer_offset
	}, ; 102: Xamarin.AndroidX.DrawerLayout
	%struct.CompressedAssemblyDescriptor {
		i32 209920, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 14686632; uint32_t buffer_offset
	}, ; 103: Xamarin.AndroidX.Fragment
	%struct.CompressedAssemblyDescriptor {
		i32 21504, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 14896552; uint32_t buffer_offset
	}, ; 104: Xamarin.AndroidX.Lifecycle.Common.Jvm
	%struct.CompressedAssemblyDescriptor {
		i32 17408, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 14918056; uint32_t buffer_offset
	}, ; 105: Xamarin.AndroidX.Lifecycle.LiveData.Core
	%struct.CompressedAssemblyDescriptor {
		i32 32256, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 14935464; uint32_t buffer_offset
	}, ; 106: Xamarin.AndroidX.Lifecycle.ViewModel.Android
	%struct.CompressedAssemblyDescriptor {
		i32 12800, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 14967720; uint32_t buffer_offset
	}, ; 107: Xamarin.AndroidX.Lifecycle.ViewModelSavedState
	%struct.CompressedAssemblyDescriptor {
		i32 36352, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 14980520; uint32_t buffer_offset
	}, ; 108: Xamarin.AndroidX.Loader
	%struct.CompressedAssemblyDescriptor {
		i32 89600, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 15016872; uint32_t buffer_offset
	}, ; 109: Xamarin.AndroidX.Navigation.Common
	%struct.CompressedAssemblyDescriptor {
		i32 18432, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 15106472; uint32_t buffer_offset
	}, ; 110: Xamarin.AndroidX.Navigation.Fragment
	%struct.CompressedAssemblyDescriptor {
		i32 58368, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 15124904; uint32_t buffer_offset
	}, ; 111: Xamarin.AndroidX.Navigation.Runtime
	%struct.CompressedAssemblyDescriptor {
		i32 28160, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 15183272; uint32_t buffer_offset
	}, ; 112: Xamarin.AndroidX.Navigation.UI
	%struct.CompressedAssemblyDescriptor {
		i32 407040, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 15211432; uint32_t buffer_offset
	}, ; 113: Xamarin.AndroidX.RecyclerView
	%struct.CompressedAssemblyDescriptor {
		i32 11264, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 15618472; uint32_t buffer_offset
	}, ; 114: Xamarin.AndroidX.SavedState
	%struct.CompressedAssemblyDescriptor {
		i32 37888, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 15629736; uint32_t buffer_offset
	}, ; 115: Xamarin.AndroidX.SwipeRefreshLayout
	%struct.CompressedAssemblyDescriptor {
		i32 57856, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 15667624; uint32_t buffer_offset
	}, ; 116: Xamarin.AndroidX.ViewPager
	%struct.CompressedAssemblyDescriptor {
		i32 38912, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 15725480; uint32_t buffer_offset
	}, ; 117: Xamarin.AndroidX.ViewPager2
	%struct.CompressedAssemblyDescriptor {
		i32 584192, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 15764392; uint32_t buffer_offset
	}, ; 118: Xamarin.Google.Android.Material
	%struct.CompressedAssemblyDescriptor {
		i32 86016, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 16348584; uint32_t buffer_offset
	}, ; 119: Xamarin.Kotlin.StdLib
	%struct.CompressedAssemblyDescriptor {
		i32 18432, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 16434600; uint32_t buffer_offset
	}, ; 120: Xamarin.KotlinX.Coroutines.Core.Jvm
	%struct.CompressedAssemblyDescriptor {
		i32 89600, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 16453032; uint32_t buffer_offset
	}, ; 121: Xamarin.KotlinX.Serialization.Core.Jvm
	%struct.CompressedAssemblyDescriptor {
		i32 261120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 16542632; uint32_t buffer_offset
	}, ; 122: MauiApp1
	%struct.CompressedAssemblyDescriptor {
		i32 256000, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 16803752; uint32_t buffer_offset
	}, ; 123: Microsoft.CSharp
	%struct.CompressedAssemblyDescriptor {
		i32 4608, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 17059752; uint32_t buffer_offset
	}, ; 124: System.Buffers
	%struct.CompressedAssemblyDescriptor {
		i32 38912, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 17064360; uint32_t buffer_offset
	}, ; 125: System.Collections.Concurrent
	%struct.CompressedAssemblyDescriptor {
		i32 39424, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 17103272; uint32_t buffer_offset
	}, ; 126: System.Collections.Immutable
	%struct.CompressedAssemblyDescriptor {
		i32 19456, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 17142696; uint32_t buffer_offset
	}, ; 127: System.Collections.NonGeneric
	%struct.CompressedAssemblyDescriptor {
		i32 16896, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 17162152; uint32_t buffer_offset
	}, ; 128: System.Collections.Specialized
	%struct.CompressedAssemblyDescriptor {
		i32 57344, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 17179048; uint32_t buffer_offset
	}, ; 129: System.Collections
	%struct.CompressedAssemblyDescriptor {
		i32 15872, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 17236392; uint32_t buffer_offset
	}, ; 130: System.ComponentModel.Primitives
	%struct.CompressedAssemblyDescriptor {
		i32 149504, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 17252264; uint32_t buffer_offset
	}, ; 131: System.ComponentModel.TypeConverter
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 17401768; uint32_t buffer_offset
	}, ; 132: System.ComponentModel
	%struct.CompressedAssemblyDescriptor {
		i32 12288, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 17406888; uint32_t buffer_offset
	}, ; 133: System.Console
	%struct.CompressedAssemblyDescriptor {
		i32 520192, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 17419176; uint32_t buffer_offset
	}, ; 134: System.Data.Common
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 17939368; uint32_t buffer_offset
	}, ; 135: System.Diagnostics.Debug
	%struct.CompressedAssemblyDescriptor {
		i32 48640, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 17944488; uint32_t buffer_offset
	}, ; 136: System.Diagnostics.DiagnosticSource
	%struct.CompressedAssemblyDescriptor {
		i32 54784, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 17993128; uint32_t buffer_offset
	}, ; 137: System.Diagnostics.Process
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 18047912; uint32_t buffer_offset
	}, ; 138: System.Diagnostics.Tools
	%struct.CompressedAssemblyDescriptor {
		i32 21504, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 18053032; uint32_t buffer_offset
	}, ; 139: System.Diagnostics.TraceSource
	%struct.CompressedAssemblyDescriptor {
		i32 40960, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 18074536; uint32_t buffer_offset
	}, ; 140: System.Drawing.Primitives
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 18115496; uint32_t buffer_offset
	}, ; 141: System.Drawing
	%struct.CompressedAssemblyDescriptor {
		i32 62464, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 18120616; uint32_t buffer_offset
	}, ; 142: System.Formats.Asn1
	%struct.CompressedAssemblyDescriptor {
		i32 22016, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 18183080; uint32_t buffer_offset
	}, ; 143: System.IO.Compression.Brotli
	%struct.CompressedAssemblyDescriptor {
		i32 33792, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 18205096; uint32_t buffer_offset
	}, ; 144: System.IO.Compression
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 18238888; uint32_t buffer_offset
	}, ; 145: System.IO.FileSystem
	%struct.CompressedAssemblyDescriptor {
		i32 27136, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 18244008; uint32_t buffer_offset
	}, ; 146: System.IO.Pipelines
	%struct.CompressedAssemblyDescriptor {
		i32 22528, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 18271144; uint32_t buffer_offset
	}, ; 147: System.IO.Pipes
	%struct.CompressedAssemblyDescriptor {
		i32 433152, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 18293672; uint32_t buffer_offset
	}, ; 148: System.Linq.Expressions
	%struct.CompressedAssemblyDescriptor {
		i32 75776, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 18726824; uint32_t buffer_offset
	}, ; 149: System.Linq
	%struct.CompressedAssemblyDescriptor {
		i32 18944, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 18802600; uint32_t buffer_offset
	}, ; 150: System.Memory
	%struct.CompressedAssemblyDescriptor {
		i32 407040, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 18821544; uint32_t buffer_offset
	}, ; 151: System.Net.Http
	%struct.CompressedAssemblyDescriptor {
		i32 66560, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 19228584; uint32_t buffer_offset
	}, ; 152: System.Net.HttpListener
	%struct.CompressedAssemblyDescriptor {
		i32 28160, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 19295144; uint32_t buffer_offset
	}, ; 153: System.Net.NameResolution
	%struct.CompressedAssemblyDescriptor {
		i32 25600, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 19323304; uint32_t buffer_offset
	}, ; 154: System.Net.NetworkInformation
	%struct.CompressedAssemblyDescriptor {
		i32 69632, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 19348904; uint32_t buffer_offset
	}, ; 155: System.Net.Primitives
	%struct.CompressedAssemblyDescriptor {
		i32 85504, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 19418536; uint32_t buffer_offset
	}, ; 156: System.Net.Requests
	%struct.CompressedAssemblyDescriptor {
		i32 150016, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 19504040; uint32_t buffer_offset
	}, ; 157: System.Net.Security
	%struct.CompressedAssemblyDescriptor {
		i32 114176, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 19654056; uint32_t buffer_offset
	}, ; 158: System.Net.Sockets
	%struct.CompressedAssemblyDescriptor {
		i32 16896, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 19768232; uint32_t buffer_offset
	}, ; 159: System.Net.WebHeaderCollection
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 19785128; uint32_t buffer_offset
	}, ; 160: System.Numerics.Vectors
	%struct.CompressedAssemblyDescriptor {
		i32 20992, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 19790248; uint32_t buffer_offset
	}, ; 161: System.ObjectModel
	%struct.CompressedAssemblyDescriptor {
		i32 77824, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 19811240; uint32_t buffer_offset
	}, ; 162: System.Private.Uri
	%struct.CompressedAssemblyDescriptor {
		i32 45056, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 19889064; uint32_t buffer_offset
	}, ; 163: System.Private.Xml.Linq
	%struct.CompressedAssemblyDescriptor {
		i32 1351168, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 19934120; uint32_t buffer_offset
	}, ; 164: System.Private.Xml
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 21285288; uint32_t buffer_offset
	}, ; 165: System.Reflection.Emit.ILGeneration
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 21290408; uint32_t buffer_offset
	}, ; 166: System.Reflection.Emit.Lightweight
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 21295528; uint32_t buffer_offset
	}, ; 167: System.Reflection.Primitives
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 21300648; uint32_t buffer_offset
	}, ; 168: System.Resources.ResourceManager
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 21305768; uint32_t buffer_offset
	}, ; 169: System.Runtime.CompilerServices.Unsafe
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 21310888; uint32_t buffer_offset
	}, ; 170: System.Runtime.Extensions
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 21316008; uint32_t buffer_offset
	}, ; 171: System.Runtime.InteropServices.RuntimeInformation
	%struct.CompressedAssemblyDescriptor {
		i32 9216, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 21321128; uint32_t buffer_offset
	}, ; 172: System.Runtime.InteropServices
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 21330344; uint32_t buffer_offset
	}, ; 173: System.Runtime.Intrinsics
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 21335464; uint32_t buffer_offset
	}, ; 174: System.Runtime.Loader
	%struct.CompressedAssemblyDescriptor {
		i32 96256, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 21340584; uint32_t buffer_offset
	}, ; 175: System.Runtime.Numerics
	%struct.CompressedAssemblyDescriptor {
		i32 8192, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 21436840; uint32_t buffer_offset
	}, ; 176: System.Runtime.Serialization.Formatters
	%struct.CompressedAssemblyDescriptor {
		i32 6144, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 21445032; uint32_t buffer_offset
	}, ; 177: System.Runtime.Serialization.Primitives
	%struct.CompressedAssemblyDescriptor {
		i32 16384, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 21451176; uint32_t buffer_offset
	}, ; 178: System.Runtime
	%struct.CompressedAssemblyDescriptor {
		i32 12800, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 21467560; uint32_t buffer_offset
	}, ; 179: System.Security.Claims
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 21480360; uint32_t buffer_offset
	}, ; 180: System.Security.Cryptography.Algorithms
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 21485480; uint32_t buffer_offset
	}, ; 181: System.Security.Cryptography.Primitives
	%struct.CompressedAssemblyDescriptor {
		i32 262656, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 21490600; uint32_t buffer_offset
	}, ; 182: System.Security.Cryptography
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 21753256; uint32_t buffer_offset
	}, ; 183: System.Text.Encoding.Extensions
	%struct.CompressedAssemblyDescriptor {
		i32 29696, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 21758376; uint32_t buffer_offset
	}, ; 184: System.Text.Encodings.Web
	%struct.CompressedAssemblyDescriptor {
		i32 377856, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 21788072; uint32_t buffer_offset
	}, ; 185: System.Text.Json
	%struct.CompressedAssemblyDescriptor {
		i32 335872, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 22165928; uint32_t buffer_offset
	}, ; 186: System.Text.RegularExpressions
	%struct.CompressedAssemblyDescriptor {
		i32 24064, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 22501800; uint32_t buffer_offset
	}, ; 187: System.Threading.Channels
	%struct.CompressedAssemblyDescriptor {
		i32 21504, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 22525864; uint32_t buffer_offset
	}, ; 188: System.Threading.Tasks.Parallel
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 22547368; uint32_t buffer_offset
	}, ; 189: System.Threading.Tasks
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 22552488; uint32_t buffer_offset
	}, ; 190: System.Threading.Thread
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 22557608; uint32_t buffer_offset
	}, ; 191: System.Threading.ThreadPool
	%struct.CompressedAssemblyDescriptor {
		i32 12288, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 22562728; uint32_t buffer_offset
	}, ; 192: System.Threading
	%struct.CompressedAssemblyDescriptor {
		i32 10752, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 22575016; uint32_t buffer_offset
	}, ; 193: System.Web.HttpUtility
	%struct.CompressedAssemblyDescriptor {
		i32 4608, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 22585768; uint32_t buffer_offset
	}, ; 194: System.Xml.Linq
	%struct.CompressedAssemblyDescriptor {
		i32 5632, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 22590376; uint32_t buffer_offset
	}, ; 195: System.Xml.ReaderWriter
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 22596008; uint32_t buffer_offset
	}, ; 196: System.Xml.XDocument
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 22601128; uint32_t buffer_offset
	}, ; 197: System
	%struct.CompressedAssemblyDescriptor {
		i32 17408, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 22606248; uint32_t buffer_offset
	}, ; 198: netstandard
	%struct.CompressedAssemblyDescriptor {
		i32 2333696, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 22623656; uint32_t buffer_offset
	}, ; 199: System.Private.CoreLib
	%struct.CompressedAssemblyDescriptor {
		i32 170496, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 24957352; uint32_t buffer_offset
	}, ; 200: Java.Interop
	%struct.CompressedAssemblyDescriptor {
		i32 22560, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 25127848; uint32_t buffer_offset
	}, ; 201: Mono.Android.Runtime
	%struct.CompressedAssemblyDescriptor {
		i32 2318336, ; uint32_t uncompressed_file_size
		i1 false, ; bool loaded
		i32 25150408; uint32_t buffer_offset
	} ; 202: Mono.Android
], align 4

@uncompressed_assemblies_data_size = dso_local local_unnamed_addr constant i32 27468744, align 4

@uncompressed_assemblies_data_buffer = dso_local local_unnamed_addr global [27468744 x i8] zeroinitializer, align 1

; Metadata
!llvm.module.flags = !{!0, !1, !7, !8, !9, !10}
!0 = !{i32 1, !"wchar_size", i32 4}
!1 = !{i32 7, !"PIC Level", i32 2}
!llvm.ident = !{!2}
!2 = !{!".NET for Android remotes/origin/release/10.0.1xx @ 9a2d211ba972d3a0c4c108e043def432f3ec2620"}
!3 = !{!4, !4, i64 0}
!4 = !{!"any pointer", !5, i64 0}
!5 = !{!"omnipotent char", !6, i64 0}
!6 = !{!"Simple C++ TBAA"}
!7 = !{i32 1, !"branch-target-enforcement", i32 0}
!8 = !{i32 1, !"sign-return-address", i32 0}
!9 = !{i32 1, !"sign-return-address-all", i32 0}
!10 = !{i32 1, !"sign-return-address-with-bkey", i32 0}
