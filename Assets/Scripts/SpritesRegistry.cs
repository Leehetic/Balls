using UnityEngine;
using System.Collections.Generic;

namespace Game.Registries //Вообще это спрайт конфиг. Я не уверен, что он вообще должен входить именно в регистры, но пока пусть будет так
{
	public class SpritesRegistry : MonoBehaviour
	{
		[SerializeField] private Sprite sprCircle;
		[SerializeField] private Sprite sprRectangle;
		
		private Dictionary<string, Sprite> sprites = new();
		
		public void Init()
		{
			sprites.Add("Circle", sprCircle);
			sprites.Add("Rectangle", sprRectangle);
		}
		
		public Sprite Get(string sprName) => sprites[sprName];
	}
}