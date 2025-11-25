
//  Microsoft (R) .NET Framework IL Disassembler.  Version 4.8.3928.0
//  Copyright (c) Microsoft Corporation.  All rights reserved.



// Metadata version: v4.0.30319
.module extern ProgA.netmodule
.assembly extern mscorlib
{
  .publickeytoken = (B7 7A 5C 56 19 34 E0 89 )                         // .z\V.4..
  .ver 4:0:0:0
}
.assembly extern System
{
  .publickeytoken = (B7 7A 5C 56 19 34 E0 89 )                         // .z\V.4..
  .ver 4:0:0:0
}
.assembly extern JP_NET.Lab1a
{
  .ver 1:1:0:1
}
.assembly ProgAB_5f
{
  .hash algorithm 0x00008004
  .ver 0:0:0:0
}
.file ClassA.netmodule
    .hash = (A6 3C 24 EC 4E 48 6F 6A F8 A2 CE 83 15 AD 0B ED   // .<$.NHoj........
             39 D6 16 1A )                                     // 9...
.file ClassB.netmodule
    .hash = (91 41 BD 74 35 EC 79 11 8F A0 6C 42 29 44 15 E3   // .A.t5.y...lB)D..
             49 8F 51 BD )                                     // I.Q.
.file ProgA.netmodule
    .hash = (93 DF 8F 33 9D C1 DD B3 A7 C3 2E 39 B7 49 65 50   // ...3.......9.IeP
             EB E5 09 8F ) 
.class extern public JP_NET.Lab1.ClassA
{
  .file ClassA.netmodule
  .class 0x02000002
}
.class extern public JP_NET.Lab1.ClassB
{
  .file ClassB.netmodule
  .class 0x02000002
}
.module ProgAB_5f.exe
// MVID: {2ADB7255-8F69-4704-839E-93874D0D5C88}
.imagebase 0x00400000
.file alignment 0x00000200
.stackreserve 0x00100000
.subsystem 0x0003       // WINDOWS_CUI
.corflags 0x00000001    //  ILONLY
// Image base: 0x06C00000


// ================== GLOBAL METHODS =========================

.method privatescope static void  __EntryPoint$PST06000001() cil managed
{
  .entrypoint
  // Code size       8 (0x8)
  .maxstack  8
  IL_0000:  tail.
  IL_0002:  call       void [.module ProgA.netmodule]JP_NET.Lab1.Program::Main()
  IL_0007:  ret
} // end of global method __EntryPoint


// =============================================================

// *********** DISASSEMBLY COMPLETE ***********************
// WARNING: Created Win32 resource file manifest_5f.res
