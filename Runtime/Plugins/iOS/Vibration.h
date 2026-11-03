#import <Foundation/Foundation.h>

@interface Vibration : NSObject

+ (BOOL)hasVibrator;
+ (void)haptic:(int)type;

@end
