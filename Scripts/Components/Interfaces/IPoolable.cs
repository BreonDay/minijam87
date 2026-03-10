using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IPoolable 
{
  ObjectPooler Pool { get; set; }
}
