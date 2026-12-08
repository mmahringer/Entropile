using Entropile.Core.Json;
using Entropile.PresentationLogic;
using Xunit;

namespace Entropile.Core.Tests
{
    /// <summary>The endless Sky: turning the phone or dragging empty sky looks around (Martin, Dec 2026).</summary>
    public class SkyLookTests
    {
        [Fact]
        public void The_first_tilt_reading_only_sets_the_reference()
        {
            var look = new SkyLook();
            look.Tilt(123, -45);
            Assert.Equal(0, look.Yaw);
            Assert.Equal(0, look.Pitch);
            look.Tilt(133, -40);
            Assert.Equal(10, look.Yaw, 9);
            Assert.Equal(5, look.Pitch, 9);
            look.PauseTilt();
            look.Tilt(500, 500);                       // after a pause: no jump
            Assert.Equal(10, look.Yaw, 9);
        }

        [Fact]
        public void Turning_right_moves_the_stars_left_and_tilting_up_moves_them_down()
        {
            var look = new SkyLook { DegreesPerScreen = 60 };
            look.Tilt(0, 0);
            look.Tilt(30, 15);
            var (x, y) = look.Shift(400);
            Assert.Equal(-200, x, 6);                  // half a screen for half a field of view
            Assert.Equal(100, y, 6);
        }

        [Fact]
        public void The_stars_follow_a_drag_and_a_fling_glides_out()
        {
            var look = new SkyLook();
            look.DragStart(0);
            for (int i = 1; i <= 5; i++) look.DragBy(0.05, 0, i * 0.05);   // a quarter screen to the right
            var (x, _) = look.Shift(400);
            Assert.Equal(100, x, 6);
            look.DragEnd(0.27);
            double before = look.Yaw;
            for (int i = 0; i < 60; i++) look.Step(1 / 30.0);
            Assert.True(look.Yaw < before);            // it glides on the same way
            double settled = look.Yaw;
            look.Step(1 / 30.0);
            Assert.Equal(settled, look.Yaw, 6);        // and stops
        }

        [Fact]
        public void Holding_still_before_letting_go_does_not_fling()
        {
            var look = new SkyLook();
            look.DragStart(0);
            look.DragBy(0.2, 0, 0.05);
            look.DragBy(0, 0, 0.1);
            look.DragEnd(0.6);
            double y = look.Yaw;
            look.Step(0.1);
            Assert.Equal(y, look.Yaw, 9);
        }

        [Fact]
        public void The_tile_offset_wraps_so_the_sky_never_ends()
        {
            var look = new SkyLook();
            look.Tilt(0, 0);
            for (int i = 1; i <= 100; i++) look.Tilt(i * 37.0, -i * 11.0);   // ten full turns and more
            var (ox, oy) = look.TileOffset(400, 500, 600);
            Assert.InRange(ox, 0, 500);
            Assert.InRange(oy, 0, 600);
            Assert.True(ox < 500 && oy < 600);
            Assert.Equal(0.5, SkyLook.Wrap(-9.5, 10), 9);
        }

        [Fact]
        public void The_bodies_sway_a_little_and_settle_back()
        {
            var look = new SkyLook();
            look.Tilt(0, 0);
            look.Tilt(90, 0);                          // a fast quarter turn
            var (sx, _) = look.Sway(400);
            Assert.True(sx < 0);                       // they lag the way the stars go
            Assert.True(System.Math.Abs(sx) <= look.MaxSway * 400 + 1e-9);
            for (int i = 0; i < 240; i++) look.Step(1 / 30.0);
            Assert.True(System.Math.Abs(look.Sway(400).x) < 0.5);
        }

        [Fact]
        public void Look_around_is_on_by_default_and_saved()
        {
            Assert.True(GameSettings.From(new JsonObject()).LookAround);
            var j = new JsonObject();
            new GameSettings { LookAround = false }.WriteTo(j);
            Assert.False(GameSettings.From(j).LookAround);
        }
    }
}
