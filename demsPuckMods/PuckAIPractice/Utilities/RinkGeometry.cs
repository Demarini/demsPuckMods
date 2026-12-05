using UnityEngine;

namespace PuckAIPractice.Utilities
{
    /// <summary>
    /// Net positions from the live scene instead of hard-coded coordinates.
    ///
    /// The mod used to assume Blue's net at z=+40.23 and Red's at z=-40.23. On B1551 the goalie AI
    /// parked the bots "out away from the crease" against those constants, so the geometry no longer
    /// matches. GoalRegistry.GetGoal(team) returns the net that <paramref name="team"/> defends
    /// (Goal.Team is the defending team: a puck entering it scores for the opposing team), and its
    /// mouth collider bounds give the real goal-mouth centre. Constants remain only as a fallback for
    /// the moment before the level has spawned.
    /// </summary>
    internal static class RinkGeometry
    {
        private const float FallbackNetZ = 40.23f;
        private static bool loggedBlue, loggedRed;

        /// <summary>Goal-mouth centre of the net <paramref name="team"/> defends, on the ice plane (y = 0).</summary>
        public static Vector3 GoalCenter(PlayerTeam team)
        {
            Goal goal = GoalRegistry.GetGoal(team);
            if (goal != null)
            {
                Vector3 c = goal.MouthBounds.center;
                var result = new Vector3(c.x, 0f, c.z);
                if (team == PlayerTeam.Blue ? !loggedBlue : !loggedRed)
                {
                    if (team == PlayerTeam.Blue) loggedBlue = true; else loggedRed = true;
                    Debug.Log($"[RinkGeometry] {team} net centre from scene: {result} (old constant z={(team == PlayerTeam.Blue ? FallbackNetZ : -FallbackNetZ)})");
                }
                return result;
            }
            return new Vector3(0f, 0f, team == PlayerTeam.Blue ? FallbackNetZ : -FallbackNetZ);
        }

        /// <summary>Same as <see cref="GoalCenter"/> with an explicit height.</summary>
        public static Vector3 NetCenter(PlayerTeam team, float y)
        {
            Vector3 c = GoalCenter(team);
            c.y = y;
            return c;
        }

        /// <summary>Unit vector from <paramref name="team"/>'s net toward centre ice (the way its goalie faces).</summary>
        public static Vector3 InRinkDirection(PlayerTeam team)
        {
            return GoalCenter(team).z > 0f ? Vector3.back : Vector3.forward;
        }

        /// <summary>Unit vector from centre ice toward <paramref name="team"/>'s net.</summary>
        public static Vector3 TowardNetDirection(PlayerTeam team)
        {
            return -InRinkDirection(team);
        }

        public static Quaternion InRinkRotation(PlayerTeam team)
        {
            return Quaternion.LookRotation(InRinkDirection(team), Vector3.up);
        }
    }
}
