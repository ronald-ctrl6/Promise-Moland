using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Script para que el PlayerController determine el tipo de bloque
// para no comparar cada tile y optimizar el proceso.
public enum BlockType { None, Dirt, HardRock, GemRock }
