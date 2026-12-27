using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace L7.Tests
{
    public sealed class FirstLightTests
    {
        private ScooterMotor _motor;
        private Rigidbody2D _body;
        private ScooterPaint _paint;
        private MatchSocket[] _sockets;
        private SlidingDoor[] _doors;
        private PaintPad[] _pads;
        private LevelExit _exit;

        private static T[] LeftToRight<T>() where T : Component =>
            Object.FindObjectsByType<T>(FindObjectsSortMode.None)
                .OrderBy(item => item.transform.position.x).ToArray();

        [UnitySetUp]
        public IEnumerator LoadLevel()
        {
            yield return SceneManager.LoadSceneAsync("FirstLight");

            // Rebind everything after a reload. Only device polling is bypassed.
            _motor = LeftToRight<ScooterMotor>().Single();
            _motor.GetComponent<ScooterInput>().enabled = false;
            _body = _motor.GetComponent<Rigidbody2D>();
            _paint = _motor.GetComponent<ScooterPaint>();
            _sockets = LeftToRight<MatchSocket>();
            _doors = LeftToRight<SlidingDoor>();
            _pads = LeftToRight<PaintPad>();
            _exit = LeftToRight<LevelExit>().Single();

            Assert.That(_sockets, Has.Length.EqualTo(3));
            Assert.That(_doors, Has.Length.EqualTo(3));
            Assert.That(_pads, Has.Length.EqualTo(2));
            yield return new WaitForSeconds(0.25f);
            Assert.That(_paint.Current, Is.EqualTo(Pigment.White));
            Assert.That(_sockets.All(s => !s.Solved));
            Assert.That(_doors.All(d => !d.IsOpen));
            Assert.That(_exit.Complete, Is.False);
        }

        [UnityTest]
        public IEnumerator RunningJumpReachesPlinthHeightAndLands()
        {
            Assert.That(_motor.IsGrounded, Is.True);
            Vector2 start = _body.position;
            _motor.SetMove(1f);
            _motor.RequestJump();

            float peak = start.y;
            var tick = new WaitForFixedUpdate();
            int maxTicks = Mathf.CeilToInt(2f / Time.fixedDeltaTime);
            for (int i = 0; i < maxTicks; i++)
            {
                yield return tick;
                peak = Mathf.Max(peak, _body.position.y);
                if (peak > start.y && _motor.IsGrounded)
                    break;
            }

            _motor.SetMove(0f);
            Assert.That(peak, Is.GreaterThan(_sockets[2].transform.position.y),
                "The default jump must reach the elevated square.");
            Assert.That(_body.position.x, Is.GreaterThan(start.x));
            Assert.That(_motor.IsGrounded, Is.True);
        }

        [UnityTest]
        public IEnumerator FullRouteWorksWithOnlyMovementAndTwoJumps()
        {
            // Walk through both ground-level matches, then jump onto the raised square.
            _motor.SetMove(1f);
            yield return TravelUntil(() => _body.position.x >= 34.6f, 8f, "approaching the ledge");
            Assert.That(_doors[0].IsOpen && _doors[1].IsOpen);
            Assert.That(_paint.Current, Is.EqualTo(Pigment.Forest));
            _motor.RequestJump();
            yield return TravelUntil(() => _body.position.x >= _pads[1].transform.position.x,
                3f, "reaching the white pad");

            _motor.SetMove(0f);
            yield return new WaitForSeconds(0.3f);
            Assert.That(_paint.Current, Is.EqualTo(Pigment.White));
            Assert.That(_doors[2].IsOpen, Is.False);

            _motor.SetMove(-1f);
            _motor.RequestJump();
            yield return TravelUntil(() => _doors[2].IsOpen, 2f, "returning to the raised square");
            _motor.SetMove(1f);
            yield return TravelUntil(() => _exit.Complete, 4f, "walking to the exit");
            Assert.That(_motor.Velocity.sqrMagnitude, Is.LessThan(0.001f));
        }

        private IEnumerator TravelUntil(System.Func<bool> reached, float seconds, string stage)
        {
            var tick = new WaitForFixedUpdate();
            int remaining = Mathf.CeilToInt(seconds / Time.fixedDeltaTime);
            while (!reached() && remaining-- > 0)
                yield return tick;
            Assert.That(reached(), Is.True, $"Stopped at {_body.position} while {stage}.");
        }

        // Use real collision callbacks without relying on frame-perfect movement.
        private IEnumerator StandAt(Component target)
        {
            Vector2 position = target.transform.position;
            if (target is PaintPad)
                position.y = 0.5f; // Pads sit flush with the ground.
            _body.linearVelocity = Vector2.zero;
            _body.position = position;
            _body.WakeUp();
            yield return new WaitForSeconds(0.35f);
        }

        [UnityTest]
        public IEnumerator OnlyMatchingSquaresOpenDoorsAndReloadResetsTheLevel()
        {
            yield return StandAt(_sockets[0]);
            Assert.That(_sockets[0].Solved && _doors[0].IsOpen);

            yield return StandAt(_sockets[1]);
            Assert.That(_sockets[1].Solved, Is.False, "White cannot fill the forest square.");
            Assert.That(_doors[1].IsOpen, Is.False);

            yield return StandAt(_pads[0]);
            Assert.That(_paint.Current, Is.EqualTo(Pigment.Forest));
            Assert.That(_doors[0].IsOpen, Is.True, "Changing color must not relock a door.");
            yield return StandAt(_sockets[1]);
            Assert.That(_sockets[1].Solved && _doors[1].IsOpen);

            yield return StandAt(_sockets[2]);
            Assert.That(_doors[2].IsOpen, Is.False, "Forest cannot fill the last white square.");
            yield return StandAt(_pads[1]);
            Assert.That(_paint.Current, Is.EqualTo(Pigment.White));
            yield return StandAt(_sockets[2]);
            Assert.That(_sockets.All(s => s.Solved));
            Assert.That(_doors.All(d => d.IsOpen));
            Assert.That(_exit.Complete, Is.False);

            yield return StandAt(_exit);
            Assert.That(_exit.Complete, Is.True);
            yield return LoadLevel();
        }
    }
}
