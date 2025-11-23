using System;

namespace Enum_Struct_Nullable
{
    public enum FireMode
    {
        Single = 0,
        Automatic = 1
    }

    public class Weapon
    {
        public int MagazineCapacity { get; private set; }
        public int BulletsInMagazine { get; private set; }
        public double EmptySeconds { get; private set; }
        public FireMode Mode { get; private set; }

        public Weapon(int magazineCapacity, int bulletsInMagazine, double emptySeconds, FireMode mode)
        {
            if (magazineCapacity <= 0) throw new ArgumentOutOfRangeException(nameof(magazineCapacity), "Capacity must be greater than zero.");
            if (bulletsInMagazine < 0 || bulletsInMagazine > magazineCapacity) throw new ArgumentOutOfRangeException(nameof(bulletsInMagazine), "Bullets must be between 0 and capacity.");
            if (emptySeconds <= 0) throw new ArgumentOutOfRangeException(nameof(emptySeconds), "Empty seconds must be greater than zero.");

            MagazineCapacity = magazineCapacity;
            BulletsInMagazine = bulletsInMagazine;
            EmptySeconds = emptySeconds;
            Mode = mode;
        }

        public void Shoot()
        {
            if (BulletsInMagazine <= 0)
            {
                Console.WriteLine("Click! No bullets.");
                return;
            }

            BulletsInMagazine--;
            Console.WriteLine("Bang! 1 bullet fired.");
            Console.WriteLine($"Remaining bullets: {BulletsInMagazine}");
        }

        public double Fire()
        {
            if (BulletsInMagazine <= 0)
            {
                Console.WriteLine("No bullets to fire.");
                return 0;
            }
            double timePerBullet = EmptySeconds / MagazineCapacity;
            int fired = BulletsInMagazine;
            double totalTime = fired * timePerBullet;

            BulletsInMagazine = 0;
            Console.WriteLine($"Fired {fired} bullets in {totalTime:F2} seconds.");
            return totalTime;
        }

        public int GetRemainBulletCount() => MagazineCapacity - BulletsInMagazine;

        public void Reload()
        {
            int needed = GetRemainBulletCount();
            if (needed == 0)
            {
                Console.WriteLine("Magazine already full.");
                return;
            }

            BulletsInMagazine = MagazineCapacity;
            Console.WriteLine($"Reloaded. Bullets: {BulletsInMagazine}");
        }

        public void ChangeFireMode()
        {
            Mode = Mode == FireMode.Single ? FireMode.Automatic : FireMode.Single;
            Console.WriteLine($"Fire mode changed to {Mode}.");
        }

        public void UpdateCapacity(int newCapacity)
        {
            if (newCapacity <= 0) throw new ArgumentOutOfRangeException(nameof(newCapacity), "Capacity must be greater than zero.");
            if (newCapacity < BulletsInMagazine)
            {
                
                BulletsInMagazine = newCapacity;
            }
            MagazineCapacity = newCapacity;
        }

        public void UpdateBullets(int newBullets)
        {
            if (newBullets < 0 || newBullets > MagazineCapacity) throw new ArgumentOutOfRangeException(nameof(newBullets));
            BulletsInMagazine = newBullets;
        }

        public void UpdateEmptySeconds(double newSeconds)
        {
            if (newSeconds <= 0) throw new ArgumentOutOfRangeException(nameof(newSeconds));
            EmptySeconds = newSeconds;
        }

        public override string ToString()
        {
            return $"Capacity: {MagazineCapacity}, Bullets: {BulletsInMagazine}, EmptySeconds: {EmptySeconds:F2}, Mode: {Mode}";
        }
    }
}